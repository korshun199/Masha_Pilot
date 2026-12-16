using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace MashaPilot
{
    /// <summary>Собирает входящие MAVLink 1/2 кадры и проверяет их штатным декодером Mission Planner.</summary>
    internal sealed class TelemetryFrames
    {
        // Неполный входящий кадр; ограничен максимальным размером MAVLink.
        private readonly List<byte> buffer = new List<byte>();
        private readonly MAVLink.MavlinkParse parser = new MAVLink.MavlinkParse();
        internal int SignedRejected { get; private set; }

        /// <summary>Сбрасывает незавершённый кадр после паузы в потоке.</summary>
        internal void ResetPartial() { buffer.Clear(); }

        /// <summary>Добавляет один байт и возвращает проверенный кадр, если он завершён.</summary>
        internal MAVLink.MAVLinkMessage Feed(byte value)
        {
            buffer.Add(value);
            while (buffer.Count > 0)
            {
                if (buffer[0] != 0xfe && buffer[0] != 0xfd) { buffer.RemoveAt(0); continue; }
                bool v2 = buffer[0] == 0xfd;
                int header = v2 ? 10 : 6;
                if (buffer.Count < header) return null;
                if (v2 && (buffer[2] & 0xfe) != 0) { buffer.RemoveAt(0); continue; }
                bool signed = v2 && (buffer[2] & 1) != 0;
                int length = header + buffer[1] + 2 + (signed ? 13 : 0);
                if (buffer.Count < length) return null;
                var bytes = buffer.GetRange(0, length).ToArray();
                if (signed) { SignedRejected++; buffer.RemoveRange(0, length); continue; }
                MAVLink.MAVLinkMessage message = null;
                try { using (var stream = new MemoryStream(bytes, false)) message = parser.ReadPacket(stream); }
                catch (Exception ex) when (ex is ArgumentException || ex is IndexOutOfRangeException || ex is InvalidDataException || ex is EndOfStreamException) { }
                if (message == null) { buffer.RemoveAt(0); continue; }
                buffer.RemoveRange(0, length);
                return message;
            }
            return null;
        }
    }

    /// <summary>Независимый снимок данных для главной страницы.</summary>
    internal sealed class TelemetrySnapshot
    {
        internal bool PortOpen, LinkFresh, HadHeartbeat, Armed, SystemFresh, HudFresh;
        internal uint SystemId, Present, Enabled, Healthy;
        internal ushort Voltage;
        internal float Altitude, GroundSpeed;
        internal string Error;
        internal int SignedRejected;
        internal StatusMessage[] Messages;
        internal long MessageVersion;
    }

    /// <summary>Хранит данные одного автопилота и ограничивает срок их действия.</summary>
    internal sealed class TelemetryState
    {
        private readonly object gate = new object();
        private bool portOpen, selected, armed;
        private uint systemId, present, enabled, healthy;
        private byte componentId;
        private ushort voltage = UInt16.MaxValue;
        private float altitude, speed;
        private long heartbeatAt, systemAt, hudAt;
        private string error;
        private int signedRejected;
        private readonly StatusMessageAssembler messageAssembler = new StatusMessageAssembler();
        private readonly List<StatusMessage> messages = new List<StatusMessage>();
        private long messageVersion;
        private static readonly long Life = Stopwatch.Frequency * 5;

        /// <summary>Отмечает открытие порта и сбрасывает предыдущую сессию.</summary>
        internal void Start()
        {
            lock (gate) { portOpen = true; selected = false; heartbeatAt = systemAt = hudAt = 0; error = null; signedRejected = 0; messages.Clear(); messageAssembler.Clear(); messageVersion++; }
        }
        /// <summary>Закрывает сессию и сохраняет описание ошибки.</summary>
        internal void Stop(string reason)
        {
            lock (gate) { StoreMessages(messageAssembler.Flush()); portOpen = false; heartbeatAt = systemAt = hudAt = 0; error = reason; }
        }
        /// <summary>Обновляет счётчик неподтверждённых подписанных кадров.</summary>
        internal void RejectedSignatures(int count) { lock (gate) signedRejected = count; }
        /// <summary>Принимает только сообщения выбранного автопилота ArduPilot.</summary>
        internal void Accept(MAVLink.MAVLinkMessage msg, long now)
        {
            if (msg == null) return;
            lock (gate)
            {
                if (!portOpen) return;
                if (msg.msgid == 0 && msg.payloadlength >= 9)
                {
                    var heartbeat = msg.ToStructure<MAVLink.mavlink_heartbeat_t>();
                    if (heartbeat.autopilot != 3 || msg.compid != 1 || msg.sysid == 0) return;
                    if (!selected) { selected = true; systemId = msg.sysid; componentId = msg.compid; }
                    if (msg.sysid != systemId || msg.compid != componentId) return;
                    armed = (heartbeat.base_mode & 128) != 0;
                    heartbeatAt = now;
                }
                if (!selected || msg.sysid != systemId) return;
                if (msg.msgid == 253 && msg.payloadlength >= 1)
                {
                    var message = msg.ToStructure<MAVLink.mavlink_statustext_t>();
                    StoreMessages(messageAssembler.Add(message, msg.compid, now));
                    return;
                }
                if (msg.compid != componentId) return;
                if (msg.msgid == 1 && msg.payloadlength >= 16)
                {
                    var status = msg.ToStructure<MAVLink.mavlink_sys_status_t>();
                    present = status.onboard_control_sensors_present;
                    enabled = status.onboard_control_sensors_enabled;
                    healthy = status.onboard_control_sensors_health;
                    voltage = status.voltage_battery;
                    systemAt = now;
                }
                else if (msg.msgid == 74 && msg.payloadlength >= 12)
                {
                    var hud = msg.ToStructure<MAVLink.mavlink_vfr_hud_t>();
                    altitude = hud.alt; speed = hud.groundspeed; hudAt = now;
                }
            }
        }
        /// <summary>Возвращает только свежие данные; устаревшие состояния не считаются исправными.</summary>
        internal TelemetrySnapshot Snapshot(long now)
        {
            lock (gate)
            {
                if (portOpen) StoreMessages(messageAssembler.Expire(now));
                bool link = portOpen && Fresh(heartbeatAt, now);
                return new TelemetrySnapshot { PortOpen = portOpen, LinkFresh = link, HadHeartbeat = selected, Armed = armed, SystemId = systemId,
                    SystemFresh = link && Fresh(systemAt, now), HudFresh = link && Fresh(hudAt, now), Present = present, Enabled = enabled,
                    Healthy = healthy, Voltage = voltage, Altitude = altitude, GroundSpeed = speed, Error = error, SignedRejected = signedRejected,
                    Messages = messages.ToArray(), MessageVersion = messageVersion };
            }
        }
        /// <summary>Сохраняет последние 100 сообщений только в памяти текущей сессии.</summary>
        private void StoreMessages(List<StatusMessage> incoming)
        {
            foreach (var message in incoming)
            {
                if (String.IsNullOrWhiteSpace(message.Text)) continue;
                messages.Add(message);
                if (messages.Count > 100) messages.RemoveAt(0);
                messageVersion++;
            }
        }
        /// <summary>Проверяет возраст данных монотонными часами.</summary>
        private static bool Fresh(long time, long now) { return time > 0 && now >= time && now - time <= Life; }
    }

    /// <summary>Принимает данные из выбранного последовательного порта без исходящих команд.</summary>
    internal sealed class SerialTelemetry : IDisposable
    {
        private readonly TelemetryState state;
        private SerialPort port;
        private Thread reader;
        private volatile bool stopping;
        internal SerialTelemetry(TelemetryState target) { if (target == null) throw new ArgumentNullException("target"); state = target; }
        /// <summary>Открывает только выбранный пользователем COM-порт.</summary>
        internal void Start(string name, int baud)
        {
            if (port != null) throw new InvalidOperationException("Порт уже открыт.");
            if (reader != null && reader.IsAlive) throw new InvalidOperationException("Предыдущее подключение ещё закрывается.");
            if (String.IsNullOrWhiteSpace(name) || baud <= 0) throw new ArgumentException("Укажите порт и скорость.");
            var candidate = new SerialPort(name, baud, Parity.None, 8, StopBits.One) { ReadTimeout = 250, DtrEnable = false, RtsEnable = false };
            try { candidate.Open(); }
            catch { candidate.Dispose(); throw; }
            port = candidate; stopping = false; state.Start();
            reader = new Thread(() => ReadLoop(candidate)) { IsBackground = true, Name = "MashaPilot telemetry" };
            try { reader.Start(); }
            catch { port.Close(); port.Dispose(); port = null; state.Stop("Не удалось запустить приём."); throw; }
        }
        /// <summary>Принимает кадры и сообщает об ошибке чтения без записи в порт.</summary>
        private void ReadLoop(SerialPort current)
        {
            var frames = new TelemetryFrames();
            try
            {
                while (!stopping)
                {
                    try
                    {
                        int value = current.ReadByte();
                        if (value < 0) continue;
                        var msg = frames.Feed((byte)value);
                        state.RejectedSignatures(frames.SignedRejected);
                        if (msg != null) state.Accept(msg, Stopwatch.GetTimestamp());
                    }
                    catch (TimeoutException) { frames.ResetPartial(); }
                }
            }
            catch (Exception ex)
            { if (!stopping) state.Stop("Ошибка порта: " + ex.Message); }
        }
        /// <summary>Останавливает приём и освобождает порт.</summary>
        public void Dispose()
        {
            stopping = true;
            var current = port; port = null;
            string error = null;
            if (current != null)
            {
                try { current.Close(); }
                catch (Exception ex) when (ex is IOException || ex is InvalidOperationException || ex is UnauthorizedAccessException) { error = "Ошибка закрытия порта: " + ex.Message; }
                finally
                {
                    try { current.Dispose(); }
                    catch (Exception ex) { if (error == null) error = "Ошибка освобождения порта: " + ex.Message; }
                }
            }
            if (reader != null && reader.IsAlive) reader.Join(1500);
            if (reader != null && !reader.IsAlive) reader = null;
            state.Stop(error);
        }
    }
}
