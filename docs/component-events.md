# Дополнительный указатель событий

Исходный коммит: `a2654e2c2e207b174135269d37fbb3e2750f3cda`. Исходные данные: `docs/routes.json`.

Все 279 записей общих групп получили предварительное направление по компоненту. Условные пути и вопросы доступности отмечены отдельно; детальная проверка каждой строки остаётся впереди.

**Это группировка событий, а не проверка каждого обработчика и не число функций.** Доступность, полнота, побочные действия и соответствие новой программе не подтверждены. Даже распределённые строки требуют отдельной проверки. См. [разбор компонентов](components.md).

| Направление | Записей |
| --- | ---: |
| 3D: доступность уточнить | 3 |
| DroneCAN: параметры узла | 9 |
| DroneCAN: файлы — требуется проверка | 7 |
| Xamarin: инфраструктура, использование уточнить | 14 |
| Видео: плагин GStreamer, проверить использование | 2 |
| Внешний сервис: доступность уточнить | 7 |
| Вспомогательный загрузчик: проверить использование | 1 |
| Дополнительно: обмен данными | 13 |
| Дополнительно: операции с устройствами | 2 |
| Дополнительно: оформление | 8 |
| Дополнительно: сценарии | 1 |
| Дополнительно: терминал SSH | 1 |
| Журналы: анализ датчиков | 14 |
| Журналы: плагин статистики | 1 |
| Карта: офлайн-кеш | 6 |
| Карта: плагин сетки | 14 |
| Карта: расчёт зоны связи | 15 |
| Команды и параметры: уточнить вызов | 6 |
| Настройка: готовые параметры рамы | 1 |
| Оборудование: подвижная база | 3 |
| Оборудование: положение антенного трекера | 2 |
| Оборудование: прошивка | 3 |
| Оборудование: редактор OSD | 14 |
| Оборудование: сервисные сообщения | 1 |
| Общая библиотека интерфейса | 36 |
| Общие сообщения: внешняя ссылка | 1 |
| Общие элементы параметров: проверить записи | 6 |
| Отдельный пример: не считать функцией без проверки | 18 |
| Отдельный редактор переводов | 3 |
| Отдельный установщик: проверить использование | 5 |
| Подключение и защита | 8 |
| Полет: следование | 2 |
| Полёт: внешний источник цели | 2 |
| Помощь и обновления | 4 |
| Проверка: команды выходам | 12 |
| Проверка: контрольные списки | 10 |
| Проверка: предупреждения | 10 |
| Средство разработки: визуализатор отладчика | 1 |
| Средство разработки: переводы | 4 |
| Файлы автопилота: MAVFTP | 9 |

## По исходным записям

| Источник и строка | Элемент и событие | Обработчик | Предварительное направление |
| --- | --- | --- | --- |
| `Common.cs:367` | linklbl — LinkClicked | `` | Общие сообщения: внешняя ссылка |
| `Controls/AuthKeys.Designer.cs:55` | dataGridView1 — CellContentClick | `dataGridView1_CellContentClick` | Подключение и защита |
| `Controls/AuthKeys.Designer.cs:83` | Save — Click | `but_save_Click` | Подключение и защита |
| `Controls/AuthKeys.Designer.cs:91` | Add — Click | `but_add_Click` | Подключение и защита |
| `Controls/AuthKeys.Designer.cs:99` | Disable Signing — Click | `but_disablesigning_Click` | Подключение и защита |
| `Controls/AuxOptions.Designer.cs:52` | Low — Click | `BUT_Low_Click` | Проверка: команды выходам |
| `Controls/AuxOptions.Designer.cs:70` | High — Click | `BUT_High_Click` | Проверка: команды выходам |
| `Controls/AuxOptions.Designer.cs:91` | Mid — Click | `But_mid_Click` | Проверка: команды выходам |
| `Controls/ConnectionOptions.Designer.cs:49` | Connect — Click | `BUT_connect_Click` | Подключение и защита |
| `Controls/ConnectionStats.Designer.cs:205` | Signing — CheckedChanged | `chk_signing_CheckedChanged` | Подключение и защита |
| `Controls/ConnectionStats.Designer.cs:212` | Mavlink 2 — CheckedChanged | `chk_mavlink2_CheckedChanged` | Подключение и защита |
| `Controls/ConnectionStats.Designer.cs:219` | Reset — Click | `but_reset_Click` | Подключение и защита |
| `Controls/DefaultSettings.Designer.cs:48` | Load Params — Click | `BUT_paramfileload_Click` | Настройка: готовые параметры рамы |
| `Controls/DevopsUI.Designer.cs:67` | but_doit — Click | `but_doit_Click` | Дополнительно: операции с устройствами |
| `Controls/DevopsUI.Designer.cs:251` | but_test — Click | `but_test_Click` | Дополнительно: операции с устройствами |
| `Controls/DigitalSkyUI.Designer.cs:48` | cmb_drones — SelectedIndexChanged | `Cmb_drones_SelectedIndexChanged` | Внешний сервис: доступность уточнить |
| `Controls/DigitalSkyUI.Designer.cs:58` | cmb_applications — SelectedIndexChanged | `Cmb_applications_SelectedIndexChanged` | Внешний сервис: доступность уточнить |
| `Controls/DigitalSkyUI.Designer.cs:79` | but_dlartifact — Click | `But_dlartifact_Click` | Внешний сервис: доступность уточнить |
| `Controls/DigitalSkyUI.Designer.cs:90` | but_login — Click | `But_login_Click` | Внешний сервис: доступность уточнить |
| `Controls/DigitalSkyUI.Designer.cs:130` | but_uploadflightlog — Click | `But_uploadflightlog_Click` | Внешний сервис: доступность уточнить |
| `Controls/DroneCANFileUI.Designer.cs:118` | listView1 — MouseDoubleClick | `ListView1_MouseDoubleClick` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:152` | downloadToolStripMenuItem — Click | `DownloadToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:159` | uploadToolStripMenuItem — Click | `UploadToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:167` | deleteToolStripMenuItem — Click | `DeleteToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:175` | renameToolStripMenuItem — Click | `RenameToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:183` | newFolderToolStripMenuItem — Click | `NewFolderToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANFileUI.Designer.cs:191` | getCRC32ToolStripMenuItem — Click | `GetCRC32ToolStripMenuItem_Click` | DroneCAN: файлы — требуется проверка |
| `Controls/DroneCANParams.Designer.cs:66` | Compare Params — Click | `BUT_compare_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:73` | Refresh Params — Click | `BUT_rerequestparams_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:80` | Write Params — Click | `BUT_writePIDS_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:87` | Save to file — Click | `BUT_save_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:94` | Load from file — Click | `BUT_load_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:123` | Commit Params — Click | `BUT_commitToFlash_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:130` | Modified — CheckedChanged | `chk_modified_CheckedChanged` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:137` | Reset to Default — Click | `BUT_reset_params_Click` | DroneCAN: параметры узла |
| `Controls/DroneCANParams.Designer.cs:179` | Params — CellContentClick | `Params_CellContentClick` | DroneCAN: параметры узла |
| `Controls/FirmwareSelectionForm.cs:96` | combo — SelectedIndexChanged | `` | Оборудование: прошивка |
| `Controls/FirmwareSelectionForm.cs:138` | _grid — CellDoubleClick | `` | Оборудование: прошивка |
| `Controls/FirmwareSelectionForm.cs:165` | _upload — Click | `` | Оборудование: прошивка |
| `Controls/FollowMe.Designer.cs:110` | CMB_updaterate — SelectedIndexChanged | `CMB_updaterate_SelectedIndexChanged` | Полет: следование |
| `Controls/FollowMe.Designer.cs:129` | BUT_connect — Click | `BUT_connect_Click` | Полет: следование |
| `Controls/GMAPCache.cs:90` | myDataGridView1 — CellClick | `` | Карта: офлайн-кеш |
| `Controls/MavCommandSelection.Designer.cs:58` | btn_AddLine — Click | `btn_AddLine_Click` | Команды и параметры: уточнить вызов |
| `Controls/MavCommandSelection.Designer.cs:68` | btn_Save — Click | `btnSave_Click` | Команды и параметры: уточнить вызов |
| `Controls/MavFTPUI.Designer.cs:122` | listView1 — MouseDoubleClick | `ListView1_MouseDoubleClick` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:162` | downloadBurstToolStripMenuItem — Click | `DownloadBurstToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:169` | downloadToolStripMenuItem — Click | `DownloadToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:176` | uploadToolStripMenuItem — Click | `UploadToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:183` | deleteToolStripMenuItem — Click | `DeleteToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:190` | renameToolStripMenuItem — Click | `RenameToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:197` | newFolderToolStripMenuItem — Click | `NewFolderToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:204` | getCRC32ToolStripMenuItem — Click | `GetCRC32ToolStripMenuItem_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavFTPUI.Designer.cs:237` | btnMountFuse — Click | `BtnMountFuse_Click` | Файлы автопилота: MAVFTP |
| `Controls/MavlinkCheckBox.cs:97` | base — CheckedChanged | `MavlinkCheckBox_CheckedChanged` | Общие элементы параметров: проверить записи |
| `Controls/MavlinkCheckBoxBitMask.cs:120` | chk — CheckedChanged | `` | Общие элементы параметров: проверить записи |
| `Controls/MavlinkComboBox.cs:70` | base — SelectedIndexChanged | `MavlinkComboBox_SelectedIndexChanged` | Общие элементы параметров: проверить записи |
| `Controls/MavlinkComboBox.cs:98` | base — SelectedIndexChanged | `MavlinkComboBox_SelectedIndexChanged` | Общие элементы параметров: проверить записи |
| `Controls/MavlinkComboBox.cs:124` | base — SelectedIndexChanged | `MavlinkComboBox_SelectedIndexChanged` | Общие элементы параметров: проверить записи |
| `Controls/MavlinkNumericUpDown.cs:121` | this — ValueChanged | `MavlinkNumericUpDown_ValueChanged` | Общие элементы параметров: проверить записи |
| `Controls/ModifyandSet.Designer.cs:53` | numericUpDown1 — ValueChanged | `numericUpDown1_ValueChanged` | Команды и параметры: уточнить вызов |
| `Controls/ModifyandSet.Designer.cs:60` | Set to This — Click | `myButton1_Click` | Команды и параметры: уточнить вызов |
| `Controls/MovingBase.Designer.cs:112` | CMB_updaterate — SelectedIndexChanged | `CMB_updaterate_SelectedIndexChanged` | Оборудование: подвижная база |
| `Controls/MovingBase.Designer.cs:131` | BUT_connect — Click | `BUT_connect_Click` | Оборудование: подвижная база |
| `Controls/MovingBase.Designer.cs:142` | CHK_updateRallyPnt — CheckedChanged | `CHK_updateRallyPnt_CheckedChanged` | Оборудование: подвижная база |
| `Controls/OpenGLtest2.cs:1030` | num_minzoom — ValueChanged | `num_minzoom_ValueChanged` | 3D: доступность уточнить |
| `Controls/OpenGLtest2.cs:1059` | num_maxzoom — ValueChanged | `num_maxzoom_ValueChanged` | 3D: доступность уточнить |
| `Controls/OpenGLtest2.cs:1089` | chk_fog — CheckedChanged | `chk_fog_CheckedChanged` | 3D: доступность уточнить |
| `Controls/PreFlight/CheckListControl.Designer.cs:47` | BUT_edit — Click | `BUT_edit_Click` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListEditor.Designer.cs:75` | BUT_Add — Click | `BUT_Add_Click` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListEditor.Designer.cs:86` | BUT_save — Click | `BUT_save_Click` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:92` | CMB_Source — SelectedIndexChanged | `CMB_Source_SelectedIndexChanged` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:102` | CMB_condition — SelectedIndexChanged | `CMB_condition_SelectedIndexChanged` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:121` | NUM_trigger — ValueChanged | `NUM_warning_ValueChanged` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:140` | but_addchild — Click | `but_addchild_Click` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:150` | but_remove — Click | `but_remove_Click` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:161` | CMB_colour1 — SelectedIndexChanged | `CMB_colour1_SelectedIndexChanged` | Проверка: контрольные списки |
| `Controls/PreFlight/CheckListInput.cs:172` | CMB_colour2 — SelectedIndexChanged | `CMB_colour2_SelectedIndexChanged` | Проверка: контрольные списки |
| `Controls/PropagationSettings.cs:110` | chk_ele — CheckedChanged | `chk_ele_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:119` | chk_terrain — CheckedChanged | `chk_terrain_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:128` | chk_rf — CheckedChanged | `chk_rf_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:137` | chk_dronedist — CheckedChanged | `chk_dronedist_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:146` | chk_homedist — CheckedChanged | `chk_homedist_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:182` | chk_showscale — CheckedChanged | `chk_showscale_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:204` | NUM_max — ValueChanged | `NUM_max_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:236` | Clearance — ValueChanged | `Clearance_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:253` | NUM_min — ValueChanged | `NUM_min_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:287` | CMB_Rotational — SelectedIndexChanged | `CMB_Rotational_SelectedIndexChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:306` | CMB_Resolution — SelectedIndexChanged | `CMB_Resolution_SelectedIndexChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:328` | NUM_range — ValueChanged | `NUM_range_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:350` | NUM_height — ValueChanged | `NUM_height_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:372` | Tolerance — ValueChanged | `Tolerance_ValueChanged` | Карта: расчёт зоны связи |
| `Controls/PropagationSettings.cs:381` | chk_setalt — CheckedChanged | `chk_setalt_CheckedChanged` | Карта: расчёт зоны связи |
| `Controls/RAW_Sensor.Designer.cs:387` | Save CSV — Click | `BUT_savecsv_Click` | Журналы: анализ датчиков |
| `Controls/RAW_Sensor.Designer.cs:403` | Update Speed — SelectedIndexChanged | `CMB_rawupdaterate_SelectedIndexChanged` | Журналы: анализ датчиков |
| `Controls/RAW_Sensor.Designer.cs:1062` | tabControl — SelectedIndexChanged | `tabControl1_SelectedIndexChanged` | Журналы: анализ датчиков |
| `Controls/RelayOptions.Designer.cs:48` | Low — Click | `BUT_Low_Click` | Проверка: команды выходам |
| `Controls/RelayOptions.Designer.cs:61` | Rename — Click | `renameToolStripMenuItem_Click` | Проверка: команды выходам |
| `Controls/RelayOptions.Designer.cs:69` | High — Click | `BUT_High_Click` | Проверка: команды выходам |
| `Controls/RelayOptions.Designer.cs:76` | Toggle — Click | `BUT_Repeat_Click` | Проверка: команды выходам |
| `Controls/SB.cs:40` | submitButton — Click | `` | Оборудование: сервисные сообщения |
| `Controls/ScriptConsole.Designer.cs:73` | Clear — Click | `BUT_clear_Click` | Дополнительно: сценарии |
| `Controls/SerialOutputCoT.Designer.cs:103` | CMB_serialport — SelectedIndexChanged | `CMB_serialport_SelectedIndexChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputCoT.Designer.cs:127` | BTN_clear_TB — Click | `BTN_clear_TB_Click` | Дополнительно: обмен данными |
| `Controls/SerialOutputCoT.Designer.cs:217` | BUT_connect — Click | `BUT_connect_Click` | Дополнительно: обмен данными |
| `Controls/SerialOutputCoT.Designer.cs:260` | CB_advancedMode — CheckedChanged | `CB_advancedMode_CheckedChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputCoT.Designer.cs:274` | chk_indent — CheckedChanged | `SettingChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputCoT.Designer.cs:297` | updateRate_numericUpDown — ValueChanged | `SettingChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputMD.Designer.cs:49` | Connect — Click | `BUT_connect_Click` | Дополнительно: обмен данными |
| `Controls/SerialOutputNMEA.Designer.cs:50` | Connect — Click | `BUT_connect_Click` | Дополнительно: обмен данными |
| `Controls/SerialOutputNMEA.Designer.cs:81` | CMB_updaterate — SelectedIndexChanged | `CMB_updaterate_SelectedIndexChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputPass.Designer.cs:59` | Connect — Click | `BUT_connect_Click` | Дополнительно: обмен данными |
| `Controls/SerialOutputPass.Designer.cs:82` | Write access — CheckedChanged | `chk_write_CheckedChanged` | Дополнительно: обмен данными |
| `Controls/SerialOutputPass.Designer.cs:96` | myDataGridView1 — CellContentClick | `myDataGridView1_CellContentClick` | Дополнительно: обмен данными |
| `Controls/SerialSupportProxy.Designer.cs:137` | BUT_connect — Click | `BUT_connect_Click` | Дополнительно: обмен данными |
| `Controls/ServoOptions.Designer.cs:51` | Low — Click | `BUT_Low_Click` | Проверка: команды выходам |
| `Controls/ServoOptions.Designer.cs:64` | Rename — Click | `renameToolStripMenuItem_Click` | Проверка: команды выходам |
| `Controls/ServoOptions.Designer.cs:72` | High — Click | `BUT_High_Click` | Проверка: команды выходам |
| `Controls/ServoOptions.Designer.cs:91` | Toggle — Click | `BUT_Repeat_Click` | Проверка: команды выходам |
| `Controls/ServoOptions.Designer.cs:106` | Mid — Click | `But_mid_Click` | Проверка: команды выходам |
| `Controls/SpectrogramUI.Designer.cs:53` | but_loadlog — Click | `but_loadlog_Click` | Журналы: анализ датчиков |
| `Controls/SpectrogramUI.Designer.cs:74` | cmb_sensor — SelectedIndexChanged | `cmb_sensor_SelectedIndexChanged` | Журналы: анализ датчиков |
| `Controls/SpectrogramUI.Designer.cs:114` | num_min — ValueChanged | `num_min_ValueChanged` | Журналы: анализ датчиков |
| `Controls/SpectrogramUI.Designer.cs:137` | num_max — ValueChanged | `num_max_ValueChanged` | Журналы: анализ датчиков |
| `Controls/SpectrogramUI.Designer.cs:165` | but_redraw — Click | `but_redraw_Click` | Журналы: анализ датчиков |
| `Controls/ThemeEditor.Designer.cs:56` | listboxThemeItems — SelectedIndexChanged | `listboxThemeItems_SelectedIndexChanged` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:84` | colorPatch — MouseDoubleClick | `colorPatch_dblclick` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:94` | btnCopy — Click | `btnCopy_Click` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:104` | btnPreview — Click | `btnPreview_Click` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:149` | btnCancel — Click | `btnCancel_Click` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:159` | btnSaveApply — Click | `btnSaveApply_Click` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:169` | btnRestore — Click | `btnRestore_Click` | Дополнительно: оформление |
| `Controls/ThemeEditor.Designer.cs:180` | cbIconSet — CheckedChanged | `cbIconSet_CheckedChanged` | Дополнительно: оформление |
| `Controls/fftui.Designer.cs:137` | chk_mag — CheckedChanged | `chk_mag_CheckedChanged` | Журналы: анализ датчиков |
| `Controls/fftui.Designer.cs:148` | but_ISBH — Click | `but_ISBH_Click` | Журналы: анализ датчиков |
| `Controls/fftui.Designer.cs:159` | but_fftimu13 — Click | `but_fftimu13_Click` | Журналы: анализ датчиков |
| `Controls/fftui.Designer.cs:170` | BUT_accgyrall — Click | `BUT_accgyrall_Click` | Журналы: анализ датчиков |
| `Controls/fftui.Designer.cs:181` | but_accgyr1 — Click | `acc1gyr1myButton1_Click` | Журналы: анализ датчиков |
| `Controls/fftui.Designer.cs:192` | BUT_runwav — Click | `BUT_runwav_Click` | Журналы: анализ датчиков |
| `Controls/paramcompare.Designer.cs:94` | BUT_save — Click | `BUT_save_Click` | Команды и параметры: уточнить вызов |
| `Controls/paramcompare.Designer.cs:108` | CHK_toggleall — CheckedChanged | `CHK_toggleall_CheckedChanged` | Команды и параметры: уточнить вызов |
| `ExtLibs/Controls/BackstageView/BackstageView.cs:254` | lnkButton — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/BackstageView/BackstageView.cs:255` | lnkButton — DoubleClick | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/Coords.Designer.cs:47` | CMB_coordsystem — SelectedIndexChanged | `CMB_coordsystem_SelectedIndexChanged` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:175` | linklbl — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:311` | but — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:329` | butyes — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:341` | butno — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:359` | butok — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/CustomMessageBox.cs:371` | butcancel — Click | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/FileBrowse.Designer.cs:62` | myButton1 — Click | `myButton1_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ImageLabel.Designer.cs:46` | PictureBox — Click | `pictureBox1_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/OptionForm.Designer.cs:43` | comboBox1 — SelectedIndexChanged | `comboBox1_SelectedIndexChanged` | Общая библиотека интерфейса |
| `ExtLibs/Controls/OptionForm.Designer.cs:53` | myButton1 — Click | `myButton1_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/OptionForm.Designer.cs:64` | myButton2 — Click | `myButton2_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ProgressReporterDialogue.designer.cs:69` | Cancel — Click | `btnCancel_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ProgressReporterDialogue.designer.cs:76` | Details... — LinkClicked | `linkLabel1_LinkClicked` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ProgressReporterDialogue.designer.cs:83` | Close — Click | `btn_Close_Click` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ProgressReporterSphere.cs:57` | CHK_rotate — CheckedChanged | `CHK_rotate_CheckedChanged` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ProgressReporterSphere.cs:79` | chk_auto — CheckedChanged | `chk_auto_CheckedChanged` | Общая библиотека интерфейса |
| `ExtLibs/Controls/RangeControl.cs:182` | numericUpDown1 — ValueChanged | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/RangeControl.cs:183` | trackBar1 — ValueChanged | `` | Общая библиотека интерфейса |
| `ExtLibs/Controls/ValuesControl.Designer.cs:47` | comboBox1 — SelectedIndexChanged | `comboBox1_SelectedIndexChanged` | Общая библиотека интерфейса |
| `ExtLibs/ExtGuided/ExtGuidedPlugin.cs:29` | item — Click | `` | Полёт: внешний источник цели |
| `ExtLibs/ExtGuided/FilePick.Designer.cs:50` | but_browse — Click | `but_browse_Click` | Полёт: внешний источник цели |
| `ExtLibs/Flasher/FlasherForm.cs:73` | button1 — Click | `button1_Click` | Вспомогательный загрузчик: проверить использование |
| `ExtLibs/GMap.NET.WindowsForms/GMap.NET.WindowsForms/TilePrefetcher.Designer.cs:106` | buttonCancel — Click | `buttonCancel_Click` | Карта: офлайн-кеш |
| `ExtLibs/GMap.NET.WindowsForms/GMap.NET.WindowsForms/TilePrefetcherMenu.Designer.cs:68` | trackBarMaxZoom — ValueChanged | `trackBarMaxZoom_ValueChanged` | Карта: офлайн-кеш |
| `ExtLibs/GMap.NET.WindowsForms/GMap.NET.WindowsForms/TilePrefetcherMenu.Designer.cs:80` | trackBarMinZoom — ValueChanged | `trackBarMinZoom_ValueChanged` | Карта: офлайн-кеш |
| `ExtLibs/GMap.NET.WindowsForms/GMap.NET.WindowsForms/TilePrefetcherMenu.Designer.cs:150` | numericUpDownMinZoom — ValueChanged | `numericUpDownMinZoom_ValueChanged` | Карта: офлайн-кеш |
| `ExtLibs/GMap.NET.WindowsForms/GMap.NET.WindowsForms/TilePrefetcherMenu.Designer.cs:174` | numericUpDownMaxZoom — ValueChanged | `numericUpDownMaxZoom_ValueChanged` | Карта: офлайн-кеш |
| `ExtLibs/GStreamerHud/MainForm.cs:229` | btnStart — Click | `btnStart_Click` | Видео: плагин GStreamer, проверить использование |
| `ExtLibs/GStreamerHud/MainForm.cs:249` | btnStop — Click | `btnStop_Click` | Видео: плагин GStreamer, проверить использование |
| `ExtLibs/ImageVisualizer/src/ImageVisualizer14/ImageForm.Designer.cs:51` | btnClose — Click | `btnClose_Click` | Средство разработки: визуализатор отладчика |
| `ExtLibs/Installer/Installer.Designer.cs:48` | but_Start — Click | `but_Start_Click` | Отдельный установщик: проверить использование |
| `ExtLibs/Installer/Installer.Designer.cs:74` | but_folder — Click | `but_folder_Click` | Отдельный установщик: проверить использование |
| `ExtLibs/Installer/Installer.Designer.cs:86` | radioButton1 — CheckedChanged | `radioButton1_CheckedChanged` | Отдельный установщик: проверить использование |
| `ExtLibs/Installer/Installer.Designer.cs:98` | radioButton2 — CheckedChanged | `radioButton2_CheckedChanged` | Отдельный установщик: проверить использование |
| `ExtLibs/Installer/Installer.Designer.cs:110` | radioButton3 — CheckedChanged | `radioButton3_CheckedChanged` | Отдельный установщик: проверить использование |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:74` | ledBulb5 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:85` | ledBulb2 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:96` | ledBulb3 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:107` | ledBulb4 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:118` | ledBulb1 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:130` | ledBulb19 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:141` | ledBulb17 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:152` | ledBulb18 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:163` | ledBulb16 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:174` | ledBulb15 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:185` | ledBulb14 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:196` | ledBulb13 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:208` | ledBulb6 — Click | `ledBulb_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/LEDBulb/Bulb/Form1.Designer.cs:221` | ledBulb7 — Click | `ledBulb7_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/MissionPlanner.Stats/StatsPlugin.cs:68` | men — Click | `` | Журналы: плагин статистики |
| `ExtLibs/OSDConfigurator/GUI/ItemControls/CommonItemControl.cs:23` | checkBox — CheckedChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ItemControls/CommonItemControl.cs:25` | label — MouseClick | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ItemControls/CommonItemControl.cs:26` | this — MouseClick | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/OptionControls/BitwiseSettingControl.cs:26` | tbValue — KeyDown | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/OptionControls/BoolSettingControl.cs:23` | checkBox — CheckedChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/OptionControls/DropdownSettingControl.cs:34` | comboValue — SelectedIndexChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/OptionControls/IntSpinSettingControl.cs:23` | numBox — ValueChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/Osd56ItemsSetup/ItemControl.Designer.cs:58` | cbType — SelectedIndexChanged | `cbType_SelectedIndexChanged` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:63` | cbReducedView — CheckedChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:64` | cbUseNameCaptions — CheckedChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:65` | cbHighDefView — CheckedChanged | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:67` | btnClearAll — Click | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:69` | btnCopy — Click | `` | Оборудование: редактор OSD |
| `ExtLibs/OSDConfigurator/GUI/ScreenControl.cs:71` | btnPaste — Click | `screen` | Оборудование: редактор OSD |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:51` | buttonMoveUp — Click | `buttonMoveUp_Click` | Общая библиотека интерфейса |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:62` | buttonMoveDown — Click | `buttonMoveDown_Click` | Общая библиотека интерфейса |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:73` | buttonShow — Click | `buttonShow_Click` | Общая библиотека интерфейса |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:84` | buttonHide — Click | `buttonHide_Click` | Общая библиотека интерфейса |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:106` | buttonOK — Click | `buttonOK_Click` | Общая библиотека интерфейса |
| `ExtLibs/ObjectListView/Utilities/ColumnSelectionForm.Designer.cs:118` | buttonCancel — Click | `buttonCancel_Click` | Общая библиотека интерфейса |
| `ExtLibs/SimpleExample/simpleexample.Designer.cs:47` | CMB_comport — Click | `CMB_comport_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/SimpleExample/simpleexample.Designer.cs:73` | but_connect — Click | `but_connect_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/SimpleExample/simpleexample.Designer.cs:83` | but_armdisarm — Click | `but_armdisarm_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/SimpleExample/simpleexample.Designer.cs:93` | but_mission — Click | `but_mission_Click` | Отдельный пример: не считать функцией без проверки |
| `ExtLibs/SimpleGrid/SimpleGridPlugin.cs:41` | but — Click | `` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:210` | NUM_UpDownFlySpeed — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:237` | NUM_spacing — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:258` | NUM_overshoot2 — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:269` | NUM_angle — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:295` | NUM_altitude — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:307` | Accept — Click | `BUT_Accept_Click` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:319` | CMB_startfrom — SelectedIndexChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:346` | NUM_Distance — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:357` | NUM_overshoot — ValueChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:381` | Internals — CheckedChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:390` | Grid — CheckedChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:399` | Markers — CheckedChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/SimpleGrid/SimpleGridUI.Designer.cs:408` | Boundary — CheckedChanged | `domainUpDown1_ValueChanged` | Карта: плагин сетки |
| `ExtLibs/TrackerHome/TrackerHomeGPS.cs:36` | obtainFrmMod — Click | `` | Оборудование: положение антенного трекера |
| `ExtLibs/TrackerHome/TrackerHomeGPS.cs:38` | setAtLoc — Click | `` | Оборудование: положение антенного трекера |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Controls/WFormsCarouselPage.cs:67` | _btnBack — Click | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Controls/WFormsCarouselPage.cs:68` | _btnForward — Click | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Controls/WFormsSearchBar.cs:88` | _btnSearch — Click | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Controls/WFormsSearchBar.cs:93` | _textbox — KeyDown | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/ButtonRenderer.cs:40` | e.NewControl — Click | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/DatePickerRenderer.cs:40` | e.NewControl — ValueChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/ImageButtonRenderer.cs:50` | e.NewControl — Click | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/ImageButtonRenderer.cs:55` | e.NewControl — KeyDown | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/ImageButtonRenderer.cs:56` | e.NewControl — KeyUp | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/PickerRenderer.cs:48` | e.NewControl — SelectedIndexChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/SliderRenderer.cs:44` | e.NewControl — ValueChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/StepperRenderer.cs:37` | e.NewControl — ValueChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin.Forms.Platform.WinForms/Renderers/SwitchRenderer.cs:37` | e.NewControl — CheckedChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/Xamarin/Xamarin/GCSViews/FlightData.xaml.cs:1588` | tracklog — ValueChanged | `` | Xamarin: инфраструктура, использование уточнить |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:126` | item — Click | `MenuClick_Copy` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:133` | item — Click | `MenuClick_SaveAs` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:154` | item — Click | `MenuClick_ShowValues` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:184` | item — Click | `MenuClick_ZoomOut` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:194` | item — Click | `MenuClick_ZoomOutAll` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.ContextMenu.cs:204` | item — Click | `MenuClick_RestoreScale` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.Designer.cs:64` | this — KeyUp | `ZedGraphControl_KeyUp` | Общая библиотека интерфейса |
| `ExtLibs/ZedGraph/ZedGraph/ZedGraphControl.Designer.cs:65` | this — KeyDown | `ZedGraphControl_KeyDown` | Общая библиотека интерфейса |
| `GCSViews/Help.Designer.cs:51` | Показать консоль(рестарт) — CheckedChanged | `CHK_showconsole_CheckedChanged` | Помощь и обновления |
| `GCSViews/Help.Designer.cs:58` | Проверить обновления — Click | `BUT_updatecheck_Click` | Помощь и обновления |
| `GCSViews/Help.Designer.cs:65` | Change Log — LinkClicked | `linkLabel1_LinkClicked` | Помощь и обновления |
| `GCSViews/Help.Designer.cs:72` | Check for BETA Updates — Click | `BUT_betaupdate_Click` | Помощь и обновления |
| `ResEdit.Designer.cs:89` | Save — Click | `button2_Click` | Средство разработки: переводы |
| `ResEdit.Designer.cs:96` | comboBox1 — SelectedIndexChanged | `comboBox1_SelectedIndexChanged` | Средство разработки: переводы |
| `ResEdit.Designer.cs:108` | Load trans — Click | `button3_Click` | Средство разработки: переводы |
| `ResEdit.Designer.cs:115` | Copy Clipboard — Click | `BUT_clipboard_Click` | Средство разработки: переводы |
| `Utilities/AirMarket.cs:133` | but_verify — Click | `but_verify_Click` | Внешний сервис: доступность уточнить |
| `Utilities/AirMarket.cs:144` | chk_enable — CheckedChanged | `chk_enable_CheckedChanged` | Внешний сервис: доступность уточнить |
| `Utilities/SSHTerminal.cs:69` | TXT_terminal — KeyDown | `` | Дополнительно: терминал SSH |
| `Warnings/WarningControl.cs:105` | CMB_Source — SelectedIndexChanged | `CMB_Source_SelectedIndexChanged` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:115` | CMB_condition — SelectedIndexChanged | `CMB_condition_SelectedIndexChanged` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:134` | NUM_warning — ValueChanged | `NUM_warning_ValueChanged` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:147` | NUM_repeattime — ValueChanged | `NUM_repeattime_ValueChanged` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:166` | but_addchild — Click | `but_addchild_Click` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:176` | but_remove — Click | `but_remove_Click` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:187` | CB_type — CheckedChanged | `CB_type_CheckedChanged` | Проверка: предупреждения |
| `Warnings/WarningControl.cs:197` | CMB_color — SelectedIndexChanged | `cmbColor_SelectedIndexChanged` | Проверка: предупреждения |
| `Warnings/WarningsManager.Designer.cs:84` | BUT_Add — Click | `BUT_Add_Click` | Проверка: предупреждения |
| `Warnings/WarningsManager.Designer.cs:94` | BUT_save — Click | `BUT_save_Click` | Проверка: предупреждения |
| `resedit/Form1.Designer.cs:101` | button1 — Click | `button1_Click` | Отдельный редактор переводов |
| `resedit/Form1.Designer.cs:112` | button2 — Click | `button2_Click` | Отдельный редактор переводов |
| `resedit/Form1.Designer.cs:140` | button3 — Click | `button3_Click` | Отдельный редактор переводов |
