using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SbisEtrn.Data.Entities;
using SbisEtrn.Helpers;
using SbisEtrn.Services;
using SemaphoreSlim = System.Threading.SemaphoreSlim;

namespace SbisEtrn.Forms
{
    public partial class MainForm : Form
    {
        private List<DocumentEntity> _documents = new List<DocumentEntity>();
        private readonly Timer _autoSyncTimer;
        private readonly SemaphoreSlim _syncLock = new SemaphoreSlim(1, 1);

        private DocumentViewerForm _viewerForm;

        public MainForm()
        {
            InitializeComponent();

            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(
        System.Windows.Forms.Application.ExecutablePath);

            _autoSyncTimer = new Timer { Interval = 5 * 60 * 1000 };
            _autoSyncTimer.Tick += async (s, e) => await AutoSyncAsync();
        }

        // ================================================================
        // Режим «занято»
        // ================================================================

        /// <summary>
        /// Включает/выключает режим занятости: курсор-часы, полоска прогресса
        /// в статус-баре, блокировка кнопок и грида.
        /// </summary>
        private void SetBusy(bool busy, string message = null)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<bool, string>(SetBusy), busy, message);
                return;
            }

            // 1. Курсор-часы.
            UseWaitCursor = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            // 2. Полоска прогресса.
            progressBar.Visible = busy;

            // 3. Блокировка интерактивных элементов.
            btnAccept.Enabled = !busy;
            btnSync.Enabled = !busy;
            btnSearch.Enabled = !busy;
            btnSettings.Enabled = !busy;
            btnDetails.Enabled = !busy;
            gridDocuments.Enabled = !busy;

            if (busy && !string.IsNullOrWhiteSpace(message))
                SetStatus(message);
        }

        // ================================================================
        // Загрузка формы
        // ================================================================

        private async void MainForm_Load(object sender, EventArgs e)
        {
            Logger.Info("========== MainForm загружена ==========");

            var settings = Program.AppServices.SettingsService.Current;

            var today = DateTime.Today;
            dtpFrom.Value = today.AddDays(-settings.DefaultPeriodDays);
            dtpTo.Value = today;

            Logger.Info($"Период: с {dtpFrom.Value:dd.MM.yyyy} по {dtpTo.Value:dd.MM.yyyy}");

            chkRememberFilter.Checked = settings.RememberLastFilter;
            if (settings.RememberLastFilter &&
                !string.IsNullOrWhiteSpace(settings.DefaultDeliveryAddressFilter))
            {
                txtDeliveryAddress.Text = settings.DefaultDeliveryAddressFilter;
            }

            chkOnlyAwaiting.Checked = settings.OnlyAwaitingFilter;

            await LoadFromCacheAsync();
            await SyncIfNeededAsync(force: _documents.Count == 0);

            _autoSyncTimer.Start();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Logger.Info("========== MainForm закрывается ==========");
            _autoSyncTimer.Stop();
            SaveFilterIfNeeded();

            if (_viewerForm != null && !_viewerForm.IsDisposed)
            {
                _viewerForm.Close();
                _viewerForm = null;
            }
        }

        // ================================================================
        // Фильтр «только ожидающие»
        // ================================================================

        private async void chkOnlyAwaiting_CheckedChanged(object sender, EventArgs e)
        {
            Logger.Info($"--- Фильтр «Только ожидающие»: " +
                        $"{chkOnlyAwaiting.Checked} ---");
            await LoadFromCacheAsync();
        }

        // ================================================================
        // Загрузка из кэша и синхронизация
        // ================================================================

        private async Task LoadFromCacheAsync()
        {
            try
            {
                SetStatus("Загрузка из кэша...");
                string addressMask = txtDeliveryAddress.Text.Trim();
                bool onlyAwaiting = chkOnlyAwaiting.Checked;

                Logger.Info($"--- Загрузка из локального кэша " +
                            $"(фильтр='{addressMask}', только ожидающие={onlyAwaiting}) ---");

                var docs = await Program.AppServices.DocumentService.GetFromCacheAsync(
                    dtpFrom.Value.Date, dtpTo.Value.Date.EndOfDay(),
                    addressMask, onlyAwaiting);

                _documents = docs.ToList();
                Logger.Info($"Загружено из кэша: {_documents.Count} документов");

                BindGrid();
                SetStatus($"Загружено из кэша: {_documents.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка чтения кэша", ex);
                ShowError("Ошибка чтения кэша", ex);
            }
        }

        private async Task SyncIfNeededAsync(bool force)
        {
            if (!await _syncLock.WaitAsync(0))
            {
                Logger.Info("Синхронизация уже выполняется — пропускаем запуск.");
                return;
            }

            try
            {
                SetBusy(true, "Синхронизация с СБИС...");
                Logger.Info("--- Синхронизация с API СБИС ---");

                int count = await Program.AppServices.SyncService.SyncIncomingAsync(
                    dtpFrom.Value.Date, dtpTo.Value.Date.EndOfDay(), force);

                if (count > 0)
                {
                    Logger.Info($"Синхронизация завершена. Получено: {count}");
                    SetStatus($"Синхронизация завершена: получено {count} документов");
                    await LoadFromCacheAsync();
                }
                else
                {
                    Logger.Info("Синхронизация не потребовалась или изменений нет.");
                    SetStatus($"Актуально: {_documents.Count} документов");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка синхронизации", ex);
                ShowError("Ошибка синхронизации", ex);
            }
            finally
            {
                SetBusy(false);
                _syncLock.Release();
            }
        }

        private async Task AutoSyncAsync()
        {
            if (!await _syncLock.WaitAsync(0))
            {
                Logger.Info("Фоновая синхронизация пропущена.");
                return;
            }

            try
            {
                Logger.Info("--- Фоновая синхронизация (по таймеру) ---");
                int count = await Program.AppServices.SyncService.SyncChangesAsync();

                if (count > 0)
                {
                    Logger.Info($"Фоновая синхронизация: обновлено {count}");
                    SetStatus($"Обновлено: {count}");
                    await LoadFromCacheAsync();
                }
                else
                {
                    SetStatus("Нет изменений");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка фоновой синхронизации", ex);
                SetStatus("Ошибка фоновой синхронизации: " + ex.Message);
            }
            finally
            {
                _syncLock.Release();
            }
        }

        // ================================================================
        // Грид
        // ================================================================

        private void BindGrid()
        {
            gridDocuments.DataSource = null;
            gridDocuments.DataSource = _documents.Select(d => new
            {
                Номер = d.Number,
                Дата = d.DocumentDate.ToFormattedString(),
                Контрагент = d.Contractor,
                Перевозчик = d.CarrierName,
                АдресДоставки = d.DeliveryAddress,
                Мест = d.PackageCount,
                Фаза = d.TransportPhase,
                Статус = d.Status,
                d.Id
            }).ToList();

            if (gridDocuments.Columns.Contains("Id"))
                gridDocuments.Columns["Id"].Visible = false;

            // Задаём относительные ширины (в % от общей ширины).
            SetColumnWeight("Номер", 12);
            SetColumnWeight("Дата", 7);
            SetColumnWeight("Контрагент", 30);
            SetColumnWeight("Перевозчик", 10);
            SetColumnWeight("АдресДоставки", 22);
            SetColumnWeight("Мест", 3);
            SetColumnWeight("Фаза", 8);
            SetColumnWeight("Статус", 8);
        }

        private void SetColumnWeight(string columnName, int weight)
        {
            if (!gridDocuments.Columns.Contains(columnName)) return;

            var col = gridDocuments.Columns[columnName];
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            col.FillWeight = weight;
        }

        private DocumentEntity GetSelected()
        {
            if (gridDocuments.CurrentRow == null || gridDocuments.CurrentRow.Index < 0)
                return null;

            var idCell = gridDocuments.CurrentRow.Cells["Id"];
            if (idCell == null || idCell.Value == null) return null;

            var id = idCell.Value as string;
            if (string.IsNullOrEmpty(id)) return null;

            return _documents.FirstOrDefault(d => d.Id == id);
        }

        // ================================================================
        // Обработчики кнопок
        // ================================================================

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            Logger.Info("--- Нажата кнопка «Найти» ---");
            SaveFilterIfNeeded();
            await LoadFromCacheAsync();
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            Logger.Info("--- Нажата кнопка «Обновить из API» (force) ---");
            SaveFilterIfNeeded();
            await SyncIfNeededAsync(force: true);
        }

        private async void btnDetails_Click(object sender, EventArgs e)
        {
            var doc = GetSelected();
            if (doc == null)
            {
                MessageBox.Show("Выберите документ в списке.",
                    "Просмотр", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await ShowDetailsAsync(doc);
        }

        private async void gridDocuments_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var doc = GetSelected();
            if (doc != null) await ShowDetailsAsync(doc);
        }

        private async Task ShowDetailsAsync(DocumentEntity doc)
        {
            try
            {
                SetStatus("Открытие документа...");
                Logger.Info($"--- Просмотр документа {doc.Id} ---");

                string url = await Program.AppServices.DocumentService
                    .GetDocumentUrlAsync(doc.Id);

                string title = string.IsNullOrWhiteSpace(doc.Number)
                    ? "Просмотр документа"
                    : $"Накладная № {doc.Number}";

                using (var form = new DocumentViewerForm(url, title))
                    form.ShowDialog(this);

                SetStatus("Готов");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка просмотра документа", ex);
                ShowError("Ошибка просмотра документа", ex);
            }
        }

        private async void btnAccept_Click(object sender, EventArgs e)
        {
            var doc = GetSelected();
            if (doc == null)
            {
                MessageBox.Show("Выберите документ для приемки.",
                    "Приемка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ---- Диалог выбора действия ----
            string action;
            using (var dlg = new Form())
            {
                dlg.Text = $"Результат приёмки по №{doc.Number}";
                dlg.ClientSize = new System.Drawing.Size(360, 140);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9F);

                var rbOk = new RadioButton
                {
                    Text = "Получен",
                    Checked = true,
                    Location = new System.Drawing.Point(20, 20),
                    AutoSize = true
                };
                var rbPart = new RadioButton
                {
                    Text = "Получен частично",
                    Location = new System.Drawing.Point(20, 50),
                    AutoSize = true
                };
                var btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new System.Drawing.Point(160, 90),
                    Size = new System.Drawing.Size(85, 30)
                };
                var btnCancel = new Button
                {
                    Text = "Отмена",
                    DialogResult = DialogResult.Cancel,
                    Location = new System.Drawing.Point(255, 90),
                    Size = new System.Drawing.Size(85, 30)
                };

                dlg.Controls.AddRange(new Control[] { rbOk, rbPart, btnOk, btnCancel });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                action = rbOk.Checked ? "Получен" : "Получен частично";
            }

            // ---- Диалог фактических данных приёмки ----
            var now = DateTime.Now;
            var data = new T3XmlBuilder.AcceptanceData
            {
                Action = action,
                ArrivalDateTime = now,
                DepartureDateTime = now.AddMinutes(10),
                AcceptanceDateTime = now,
                AcceptedPackages = 0,
                AcceptedGrossWeight = 0m,
                StateComment = "ОК"
            };

            bool askPackages = action == "Получен частично";

            using (var dlg = new Form())
            {
                dlg.Text = "Фактические данные приёмки";
                dlg.ClientSize = new System.Drawing.Size(460, askPackages ? 320 : 200);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9F);

                int y = 15;

                var lblArr = new Label
                {
                    Text = "Факт. прибытие ТС:",
                    Location = new System.Drawing.Point(15, y),
                    AutoSize = true
                };
                var dtpArr = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd.MM.yyyy HH:mm",
                    Location = new System.Drawing.Point(220, y - 2),
                    Size = new System.Drawing.Size(180, 23),
                    Value = now
                };
                y += 35;

                var lblDep = new Label
                {
                    Text = "Факт. убытие ТС:",
                    Location = new System.Drawing.Point(15, y),
                    AutoSize = true
                };
                var dtpDep = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd.MM.yyyy HH:mm",
                    Location = new System.Drawing.Point(220, y - 2),
                    Size = new System.Drawing.Size(180, 23),
                    Value = now.AddMinutes(30)
                };
                y += 35;

                NumericUpDown numPackages = null;
                NumericUpDown numGross = null;
                TextBox txtState = null;

                if (askPackages)
                {
                    var lblPackages = new Label
                    {
                        Text = "Принято мест:",
                        Location = new System.Drawing.Point(15, y),
                        AutoSize = true
                    };
                    numPackages = new NumericUpDown
                    {
                        Location = new System.Drawing.Point(220, y - 2),
                        Size = new System.Drawing.Size(120, 23),
                        Minimum = 0,
                        Maximum = 100000,
                        Value = doc.PackageCount ?? 0
                    };
                    y += 35;

                    var lblGross = new Label
                    {
                        Text = "Вес брутто, кг:",
                        Location = new System.Drawing.Point(15, y),
                        AutoSize = true
                    };
                    numGross = new NumericUpDown
                    {
                        Location = new System.Drawing.Point(220, y - 2),
                        Size = new System.Drawing.Size(120, 23),
                        Minimum = 0,
                        Maximum = 1000000,
                        DecimalPlaces = 3,
                        Value = doc.GrossWeight ?? 0m
                    };
                    y += 35;

                    var lblState = new Label
                    {
                        Text = "Состояние:",
                        Location = new System.Drawing.Point(15, y),
                        AutoSize = true
                    };
                    y += 22;
                    txtState = new TextBox
                    {
                        Location = new System.Drawing.Point(15, y),
                        Size = new System.Drawing.Size(425, 60),
                        Multiline = true,
                        Text = "Принято частично"
                    };
                    y += 70;
                }

                var btnOk2 = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new System.Drawing.Point(250, y),
                    Size = new System.Drawing.Size(90, 30)
                };
                var btnCancel2 = new Button
                {
                    Text = "Отмена",
                    DialogResult = DialogResult.Cancel,
                    Location = new System.Drawing.Point(350, y),
                    Size = new System.Drawing.Size(90, 30)
                };

                dlg.Controls.Add(lblArr);
                dlg.Controls.Add(dtpArr);
                dlg.Controls.Add(lblDep);
                dlg.Controls.Add(dtpDep);

                if (askPackages)
                {
                    dlg.Controls.Add(numPackages);
                    dlg.Controls.Add(numGross);
                    dlg.Controls.Add(txtState);
                }

                dlg.Controls.Add(btnOk2);
                dlg.Controls.Add(btnCancel2);
                dlg.AcceptButton = btnOk2;
                dlg.CancelButton = btnCancel2;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                data.ArrivalDateTime = dtpArr.Value;
                data.DepartureDateTime = dtpDep.Value;
                data.AcceptanceDateTime = now;

                if (askPackages)
                {
                    data.AcceptedPackages = (int)numPackages.Value;
                    data.AcceptedGrossWeight = numGross.Value;
                    data.StateComment = string.IsNullOrWhiteSpace(txtState.Text)
                        ? "ОК"
                        : txtState.Text.Trim();
                }
            }

            string thumbprint = Program.AppServices.SettingsService
                .Current.CertificateThumbprint;

            if (string.IsNullOrWhiteSpace(thumbprint))
            {
                MessageBox.Show("В настройках не выбран сертификат.",
                    "Приёмка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetBusy(true, $"Приёмка груза №{doc.Number}...");
                Logger.Info($"--- Приемка: {doc.Id}, действие={action}, " +
                            $"прибытие={data.ArrivalDateTime:dd.MM.yyyy HH:mm}, " +
                            $"убытие={data.DepartureDateTime:dd.MM.yyyy HH:mm} ---");

                await Program.AppServices.DocumentService.AcceptCargoAsync(
                    doc.Id, thumbprint, action, comment: null, acceptanceData: data);

                MessageBox.Show($"Приемка выполнена: {action}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadFromCacheAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка приемки", ex);
                ShowError("Ошибка приемки", ex);
            }
            finally
            {
                SetBusy(false);
                SetStatus("Готов");
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Logger.Info("--- Открытие настроек ---");
            using (var form = new SettingsForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    var settings = Program.AppServices.SettingsService.Current;
                    chkRememberFilter.Checked = settings.RememberLastFilter;
                    if (settings.RememberLastFilter)
                        txtDeliveryAddress.Text = settings.DefaultDeliveryAddressFilter;
                    Logger.Info("Настройки сохранены.");
                }
            }
        }

        // ================================================================
        // Вспомогательные
        // ================================================================

        private void SaveFilterIfNeeded()
        {
            try
            {
                Logger.Info($"Сохранение фильтров: " +
                            $"адрес='{txtDeliveryAddress.Text.Trim()}', " +
                            $"запомнить={chkRememberFilter.Checked}, " +
                            $"только ожидающие={chkOnlyAwaiting.Checked}");

                Program.AppServices.SettingsService
                    .UpdateFiltersAsync(
                        txtDeliveryAddress.Text.Trim(),
                        chkRememberFilter.Checked,
                        chkOnlyAwaiting.Checked)
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось сохранить фильтры: {ex.Message}");
            }
        }

        private void SetStatus(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(SetStatus), text);
                return;
            }
            lblStatus.Text = text;
        }

        private void ShowError(string title, Exception ex)
        {
            SetStatus(title + ": " + ex.Message);

            MessageBox.Show(
                $"{title}:\n{ex.Message}\n\n" +
                $"Подробности смотрите в логе:\n{Logger.CurrentLogPath}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}