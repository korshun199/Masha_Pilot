using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace MashaPilot
{
    /// <summary>Полученное сообщение автопилота; время относится к приёму программой.</summary>
    internal sealed class StatusMessage
    {
        internal readonly string Text;
        internal readonly byte Severity;
        internal readonly bool Complete;
        internal readonly byte ComponentId;
        internal readonly DateTime ReceivedLocal;
        internal StatusMessage(string text, byte severity, bool complete, byte componentId)
            : this(text, severity, complete, componentId, DateTime.Now) { }
        internal StatusMessage(string text, byte severity, bool complete, byte componentId, DateTime receivedLocal)
        { Text = text; Severity = severity; Complete = complete; ComponentId = componentId; ReceivedLocal = receivedLocal; }
    }

    /// <summary>Собирает фрагменты STATUSTEXT, ограничивая память и время ожидания.</summary>
    internal sealed class StatusMessageAssembler
    {
        private sealed class Pending
        {
            internal readonly SortedDictionary<int, byte[]> Chunks = new SortedDictionary<int, byte[]>();
            internal long Last;
            internal byte Severity;
            internal int Expected = -1;
            internal bool Inconsistent;
            internal DateTime ReceivedLocal;
            internal byte ComponentId;
        }
        private readonly Dictionary<uint, Pending> pending = new Dictionary<uint, Pending>();
        private static readonly long Timeout = 2 * Stopwatch.Frequency;
        private const int PendingLimit = 32;
        private const int ChunkSize = 50;

        /// <summary>Очищает незавершённые сообщения при смене сессии.</summary>
        internal void Clear() { pending.Clear(); }

        /// <summary>Добавляет фрагмент и выдаёт готовые или вытесненные сообщения.</summary>
        internal List<StatusMessage> Add(MAVLink.mavlink_statustext_t msg, byte componentId, long now)
        {
            var results = Expire(now);
            var part = Trim(msg.text);
            if (msg.id == 0)
            {
                string text = Decode(part);
                if (!String.IsNullOrWhiteSpace(text)) results.Add(new StatusMessage(text, msg.severity, true, componentId));
                return results;
            }
            uint key = ((uint)componentId << 16) | msg.id;
            Pending item;
            if (!pending.TryGetValue(key, out item))
            {
                if (pending.Count >= PendingLimit) EvictOldest(results);
                item = new Pending { Severity = msg.severity, ComponentId = componentId };
                pending.Add(key, item);
            }
            byte[] previous;
            if (msg.chunk_seq == 0 && item.Chunks.TryGetValue(0, out previous) && !Equal(previous, part))
            {
                results.Add(Join(item, false));
                item = new Pending { Severity = msg.severity, ComponentId = componentId };
                pending[key] = item;
            }
            if (item.Severity != msg.severity) item.Inconsistent = true;
            item.Last = now;
            item.ReceivedLocal = DateTime.Now;
            item.Chunks[msg.chunk_seq] = part;
            if (part.Length < ChunkSize)
            {
                int expected = msg.chunk_seq + 1;
                if (item.Expected >= 0 && item.Expected != expected) item.Inconsistent = true;
                item.Expected = expected;
            }
            if (item.Expected > 0 && item.Chunks.Count == item.Expected)
            {
                bool contiguous = true;
                for (int i = 0; i < item.Expected; i++) if (!item.Chunks.ContainsKey(i)) { contiguous = false; break; }
                if (contiguous)
                {
                    pending.Remove(key);
                    results.Add(Join(item, !item.Inconsistent));
                }
            }
            return results;
        }

        /// <summary>Выдаёт неполные сообщения после истечения срока ожидания.</summary>
        internal List<StatusMessage> Expire(long now)
        {
            var results = new List<StatusMessage>();
            var remove = new List<uint>();
            foreach (var pair in pending)
                if (now >= pair.Value.Last && now - pair.Value.Last >= Timeout) remove.Add(pair.Key);
            foreach (uint id in remove) { results.Add(Join(pending[id], false)); pending.Remove(id); }
            return results;
        }

        /// <summary>Сохраняет неполные фрагменты при завершении приёма.</summary>
        internal List<StatusMessage> Flush()
        {
            var results = new List<StatusMessage>();
            foreach (var item in pending.Values) results.Add(Join(item, false));
            pending.Clear();
            return results;
        }

        /// <summary>Вытесняет старейшую незавершённую запись с отметкой неполноты.</summary>
        private void EvictOldest(List<StatusMessage> results)
        {
            uint oldest = 0; long time = Int64.MaxValue;
            foreach (var pair in pending) if (pair.Value.Last < time) { oldest = pair.Key; time = pair.Value.Last; }
            results.Add(Join(pending[oldest], false)); pending.Remove(oldest);
        }

        /// <summary>Склеивает байты до декодирования UTF-8 и отмечает пропуски.</summary>
        private static StatusMessage Join(Pending item, bool complete)
        {
            var gap = Encoding.UTF8.GetBytes(" … ");
            using (var buffer = new MemoryStream())
            {
                int next = 0;
                foreach (var part in item.Chunks)
                {
                    if (part.Key != next) buffer.Write(gap, 0, gap.Length);
                    buffer.Write(part.Value, 0, part.Value.Length);
                    next = part.Key + 1;
                }
                return new StatusMessage(Decode(buffer.ToArray()), item.Severity, complete, item.ComponentId, item.ReceivedLocal);
            }
        }

        /// <summary>Убирает завершающий нулевой байт в поле размером 50 байтов.</summary>
        private static byte[] Trim(byte[] bytes)
        {
            if (bytes == null) return new byte[0];
            int length = Array.IndexOf(bytes, (byte)0);
            if (length < 0) length = bytes.Length;
            var result = new byte[length]; Array.Copy(bytes, result, length); return result;
        }
        /// <summary>Заменяет управляющие символы при отображении текста.</summary>
        private static string Decode(byte[] bytes)
        {
            string text = Encoding.UTF8.GetString(bytes);
            var clean = new StringBuilder(text.Length);
            foreach (char value in text) clean.Append(Char.IsControl(value) ? ' ' : value);
            return clean.ToString();
        }
        /// <summary>Сопоставляет повторный первый фрагмент с прежним.</summary>
        private static bool Equal(byte[] first, byte[] second)
        {
            if (first.Length != second.Length) return false;
            for (int i = 0; i < first.Length; i++) if (first[i] != second[i]) return false;
            return true;
        }
    }
}
