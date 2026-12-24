using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SbisEtrn.Data.Entities;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using SbisEtrn.Services;
using SemaphoreSlim = System.Threading.SemaphoreSlim;

namespace SbisEtrn.Forms
{
    public partial class MainForm : Form
    {
        private List<DocumentEntity> _documents = new List<DocumentEntity>();
        private readonly Timer _autoSyncTimer;
        private readonly SemaphoreSlim _syncLock = new SemaphoreSlim(1, 1);
        private readonly System.Drawing.Icon _appIcon;

        // ---- Текущая организация (для фильтрации накладных) ----
        private bool _loadingOrganizations;
        private bool _initialized;
        private string _selectedOrganizationKey;
        private string _selectedOrganizationName;
        private string _savedOrganizationKey;
        private string _certificateInn;

        public MainForm()
        {
            InitializeComponent();
            UiTheme.EnableDarkTitleBar(this);

            _appIcon = System.Drawing.Icon.ExtractAssociatedIcon(
                Application.ExecutablePath);
            if (_appIcon != null)
                Icon = _appIcon;

            gridDocuments.CellPainting += GridDocuments_CellPainting;
            gridDocuments.CellFormatting += GridDocuments_CellFormatting;
            gridDocuments.Paint += GridDocuments_Paint;
            gridDocuments.Resize += (s, e) => LayoutGridColumns();

            _autoSyncTimer = new Timer { Interval = 5 * 60 * 1000 };
            _autoSyncTimer.Tick += async (s, e) => await AutoSyncAsync();

            UpdateThemeButton();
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
            cmbOrganization.Enabled = !busy;
            dtpFrom.Enabled = !busy;
            dtpTo.Enabled = !busy;
            txtDeliveryAddress.Enabled = !busy;
            chkRememberFilter.Enabled = !busy;
            chkOnlyAwaiting.Enabled = !busy;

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

            await InitializeOrganizationsAsync();
            _initialized = true;

            await LoadFromCacheAsync();
            await SyncIfNeededAsync(force: _documents.Count == 0);

            _autoSyncTimer.Start();
        }

        // ================================================================
        // Текущая организация
        // ================================================================

        /// <summary>
        /// Определяет организацию, документы которой показывать при старте:
        /// сохранённый ранее выбор для сертификата → ИНН из сертификата → первая
        /// организация в кэше.
        /// </summary>
        private async Task InitializeOrganizationsAsync()
        {
            var settings = Program.AppServices.SettingsService.Current;
            string thumbprint = settings.CertificateThumbprint;

            try
            {
                _savedOrganizationKey = await Program.AppServices.SettingsService
                    .GetOrganizationKeyForCertificateAsync(thumbprint)
                    .ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось прочитать выбранную организацию: {ex.Message}");
            }

            try
            {
                _certificateInn = CertificateHelper.GetCertificateInn(thumbprint);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось получить ИНН из сертификата: {ex.Message}");
            }

            await RefreshOrganizationsAsync();
        }

        /// <summary>
        /// Обновляет выпадающий список организаций по локальному кэшу,
        /// сохраняя текущий выбор (если организация ещё присутствует).
        /// </summary>
        private async Task RefreshOrganizationsAsync()
        {
            List<OrganizationEntity> organizations;
            try
            {
                organizations = (await Program.AppServices.DocumentService
                    .GetOrganizationsAsync().ConfigureAwait(true)).ToList();
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось получить список организаций: {ex.Message}");
                organizations = new List<OrganizationEntity>();
            }

            string targetKey = !string.IsNullOrWhiteSpace(_selectedOrganizationKey)
                ? _selectedOrganizationKey
                : _savedOrganizationKey;

            var selected = FindOrganization(organizations, targetKey);

            if (selected == null && !string.IsNullOrWhiteSpace(_certificateInn))
            {
                selected = organizations.FirstOrDefault(o =>
                    string.Equals(o.Key, "INN:" + _certificateInn,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (selected == null && organizations.Count > 0)
                selected = organizations[0];

            _loadingOrganizations = true;
            try
            {
                cmbOrganization.DataSource = null;
                cmbOrganization.DisplayMember = nameof(OrganizationEntity.DisplayName);
                cmbOrganization.ValueMember = nameof(OrganizationEntity.Key);
                cmbOrganization.DataSource = organizations;

                if (selected != null)
                {
                    int index = organizations.FindIndex(o =>
                        string.Equals(o.Key, selected.Key, StringComparison.OrdinalIgnoreCase));
                    if (index >= 0) cmbOrganization.SelectedIndex = index;
                }
            }
            finally
            {
                _loadingOrganizations = false;
            }

            if (selected != null)
            {
                _selectedOrganizationKey = selected.Key;
                _selectedOrganizationName = selected.Name;

                if (!string.Equals(_savedOrganizationKey, selected.Key,
                        StringComparison.OrdinalIgnoreCase))
                {
                    _savedOrganizationKey = selected.Key;
                    await TrySaveOrganizationSelectionAsync(selected.Key)
                        .ConfigureAwait(true);
                }

                Logger.Info($"Текущая организация: {selected.Name} ({selected.Key}), " +
                            $"документов: {selected.DocumentsCount}");
            }
            else
            {
                _selectedOrganizationKey = null;
                _selectedOrganizationName = null;
                Logger.Info("Организации в кэше не найдены — фильтр по организации не применяется.");
            }
        }

        private static OrganizationEntity FindOrganization(
            List<OrganizationEntity> organizations, string key)
        {
            if (string.IsNullOrWhiteSpace(key) || organizations == null) return null;

            string trimmed = key.Trim();
            var byKey = organizations.FirstOrDefault(o =>
                string.Equals(o.Key, trimmed, StringComparison.OrdinalIgnoreCase));
            if (byKey != null) return byKey;

            // Старый ключ NAME:… может соответствовать организации с ключом INN:…
            if (trimmed.StartsWith("NAME:", StringComparison.OrdinalIgnoreCase))
            {
                string name = trimmed.Substring(5).Trim();
                return organizations.FirstOrDefault(o =>
                    string.Equals((o.Name ?? string.Empty).Trim(), name,
                        StringComparison.OrdinalIgnoreCase));
            }

            return null;
        }

        private async Task TrySaveOrganizationSelectionAsync(string organizationKey)
        {
            try
            {
                string thumbprint = Program.AppServices.SettingsService
                    .Current.CertificateThumbprint;
                await Program.AppServices.SettingsService
                    .SaveOrganizationKeyForCertificateAsync(thumbprint, organizationKey)
                    .ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось сохранить выбор организации: {ex.Message}");
            }
        }

        private async void cmbOrganization_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingOrganizations) return;
            if (!(cmbOrganization.SelectedItem is OrganizationEntity org)) return;
            if (string.Equals(org.Key, _selectedOrganizationKey,
                    StringComparison.OrdinalIgnoreCase))
                return;

            _selectedOrganizationKey = org.Key;
            _selectedOrganizationName = org.Name;
            _savedOrganizationKey = org.Key;

            Logger.Info($"--- Выбрана организация: {org.Name} ({org.Key}) ---");

            await TrySaveOrganizationSelectionAsync(org.Key);
            await LoadFromCacheAsync();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Logger.Info("========== MainForm закрывается ==========");
            _autoSyncTimer.Stop();
            SaveFilterIfNeeded();
        }

        // ================================================================
        // Фильтр «только ожидающие»
        // ================================================================

        private async void chkOnlyAwaiting_CheckedChanged(object sender, EventArgs e)
        {
            if (!_initialized) return;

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
                            $"(организация='{_selectedOrganizationName ?? "все"}', " +
                            $"фильтр='{addressMask}', только ожидающие={onlyAwaiting}) ---");

                var docs = await Program.AppServices.DocumentService.GetFromCacheAsync(
                    dtpFrom.Value.Date, dtpTo.Value.Date.EndOfDay(),
                    addressMask, onlyAwaiting,
                    _selectedOrganizationKey, _selectedOrganizationName);

                _documents = docs.ToList();
                Logger.Info($"Загружено из кэша: {_documents.Count} документов");

                BindGrid();
                UpdateUpdatedTime();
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

            Exception syncError = null;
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
                    await RefreshOrganizationsAsync();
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
                syncError = ex;
            }
            finally
            {
                SetBusy(false);
                _syncLock.Release();
            }

            if (syncError != null)
                ShowError("Ошибка синхронизации", syncError);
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
                    await RefreshOrganizationsAsync();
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

            // Раскладываем колонки по ширине таблицы.
            LayoutGridColumns();

            // Заголовки — как в остальных приложениях: мелкими прописными.
            foreach (DataGridViewColumn column in gridDocuments.Columns)
            {
                if (column.Visible)
                    column.HeaderText = column.HeaderText.ToUpperInvariant();
            }

            // В подсказке к контрагенту — полное наименование.
            if (gridDocuments.Columns.Contains("Контрагент"))
            {
                foreach (DataGridViewRow row in gridDocuments.Rows)
                {
                    var cell = row.Cells["Контрагент"];
                    string full = Convert.ToString(cell.Value);
                    if (!string.IsNullOrWhiteSpace(full))
                        cell.ToolTipText = full.Trim();
                }
            }

            if (gridDocuments.Columns.Contains("Мест"))
            {
                var cellStyle = gridDocuments.Columns["Мест"].DefaultCellStyle.Clone();
                cellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridDocuments.Columns["Мест"].DefaultCellStyle = cellStyle;
            }

            UpdateStats();
        }

        private void UpdateStats()
        {
            int total = _documents.Count;
            int awaiting = _documents.Count(d => !IsFinalStatus(d.Status) && d.StateCode != 4 && d.StateCode != 7);

            lblDocCount.Text = total == 1
                ? "1 накладная"
                : $"{total} накладных";
            lblAwaitingCount.Text = $"Ожидают приёмки: {awaiting}";
            lblCardCount.Text = total == 1
                ? "1 документ"
                : $"{total} документов";
        }

        private static bool IsFinalStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            string s = status.ToLowerInvariant();
            return s.Contains("доставлен") || s.Contains("завершен") ||
                   s.Contains("завершён") || s.Contains("выдан") ||
                   s.Contains("успешно");
        }

        private void UpdateUpdatedTime()
        {
            lblUpdated.Text = "Обновлено: " + DateTime.Now.ToString("HH:mm:ss");
        }

        // ================================================================
        // Отрисовка таблицы (цветные «пилюли» статуса и фазы)
        // ================================================================

        /// <summary>
        /// Сокращает наименование контрагента в списке
        /// (полное наименование остаётся в подсказке).
        /// </summary>
        private void GridDocuments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gridDocuments.Columns[e.ColumnIndex].Name != "Контрагент") return;

            string full = Convert.ToString(e.Value);
            if (string.IsNullOrWhiteSpace(full)) return;

            string shortName = ShortNameFormatter.Shorten(full);
            if (!string.Equals(shortName, full, StringComparison.Ordinal))
            {
                e.Value = shortName;
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Рисует ровную нижнюю границу заголовков таблицы на всю ширину.
        /// </summary>
        private void GridDocuments_Paint(object sender, PaintEventArgs e)
        {
            int y = gridDocuments.ColumnHeadersHeight - 1;
            if (y <= 0) return;

            using (var pen = new Pen(UiTheme.Border))
                e.Graphics.DrawLine(pen, 0, y, gridDocuments.ClientSize.Width, y);
        }

        private void GridDocuments_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = gridDocuments.Columns[e.ColumnIndex].Name;
            if (columnName != "Статус" && columnName != "Фаза") return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background |
                                  DataGridViewPaintParts.Border);

            string text = Convert.ToString(e.Value)?.Trim();
            if (columnName == "Статус")
            {
                GetStatusColors(text, out Color bg, out Color fg, out Color dot);
                DrawPill(e.Graphics, e.CellBounds, text, bg, fg, dot, true);
            }
            else
            {
                string phase = text?.ToLowerInvariant() ?? string.Empty;
                if (phase.Contains("получен"))
                {
                    // Фаза, на которой подписывается документ — выделяем цветом.
                    DrawPill(e.Graphics, e.CellBounds, text, UiTheme.WarningBg,
                        UiTheme.Warning, UiTheme.Warning, true);
                }
                else
                {
                    DrawPill(e.Graphics, e.CellBounds, text, UiTheme.NeutralBg,
                        UiTheme.NeutralText, Color.Empty, false);
                }
            }

            e.Handled = true;
        }

        private static void GetStatusColors(string status, out Color bg, out Color fg, out Color dot)
        {
            bg = UiTheme.NeutralBg;
            fg = UiTheme.NeutralText;
            dot = UiTheme.Info;

            if (string.IsNullOrWhiteSpace(status)) return;

            string s = status.ToLowerInvariant();

            if (s.Contains("доставлен") || s.Contains("завершен") ||
                s.Contains("завершён") || s.Contains("выдан") ||
                s.Contains("успешно"))
            {
                bg = UiTheme.SuccessBg;
                fg = UiTheme.Success;
                dot = UiTheme.Success;
            }
            else if (s.Contains("отправ") || s.Contains("пересыл") ||
                     s.Contains("роуминг") || s.Contains("гис"))
            {
                bg = UiTheme.WarningBg;
                fg = UiTheme.Warning;
                dot = UiTheme.Warning;
            }
            else if (s.Contains("обработке") || s.Contains("получение") ||
                     s.Contains("приемк") || s.Contains("приёмк"))
            {
                bg = UiTheme.InfoBg;
                fg = UiTheme.Info;
                dot = UiTheme.Info;
            }
        }

        private static void DrawPill(Graphics g, Rectangle cellBounds, string text,
            Color bg, Color fg, Color dot, bool withDot)
        {
            // Graphics у DataGridView общий для всех ячеек: обязательно
            // возвращаем режим сглаживания, иначе он остаётся AntiAlias и
            // границы строк начинают «подмешивать» старую картинку из буфера.
            var savedSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                DrawPillCore(g, cellBounds, text, bg, fg, dot, withDot);
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }

        private static void DrawPillCore(Graphics g, Rectangle cellBounds, string text,
            Color bg, Color fg, Color dot, bool withDot)
        {
            string display = string.IsNullOrWhiteSpace(text) ? "—" : text.Trim();
            var textSize = UiTheme.MeasureText(g, display, UiTheme.PillFont);

            int paddingX = 9;
            int dotW = withDot ? 5 + 6 : 0;
            int pillHeight = 20;
            int maxWidth = Math.Max(20, cellBounds.Width - 14);
            int pillWidth = Math.Min(maxWidth, paddingX * 2 + dotW + textSize.Width);

            int x = cellBounds.X + 8;
            int y = cellBounds.Y + (cellBounds.Height - pillHeight) / 2;
            var pillRect = new Rectangle(x, y, Math.Max(12, pillWidth), pillHeight);

            using (var path = UiTheme.RoundedRect(pillRect, pillHeight / 2f))
            using (var brush = new SolidBrush(bg))
                g.FillPath(brush, path);

            int textX = x + paddingX;
            if (withDot)
            {
                var dotRect = new RectangleF(textX, y + (pillHeight - 5f) / 2f, 5f, 5f);
                using (var dotBrush = new SolidBrush(dot))
                    g.FillEllipse(dotBrush, dotRect);
                textX += 10;
            }

            int textWidth = Math.Max(0, pillRect.Right - paddingX - textX);
            var textRect = new Rectangle(textX, y, textWidth, pillHeight);
            TextRenderer.DrawText(g, display, UiTheme.PillFont, textRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine);
        }

        /// <summary>
        /// Раскладывает колонки по ширине таблицы: служебные колонки —
        /// фиксированной ширины, остальное место делится между контрагентом,
        /// перевозчиком и адресом доставки.
        /// </summary>
        private void LayoutGridColumns()
        {
            if (gridDocuments.Columns.Count == 0) return;

            // Запас под вертикальную полосу прокрутки, чтобы не появлялась
            // горизонтальная.
            int width = gridDocuments.ClientSize.Width - 18;
            if (width < 620) width = 620;

            const int numberW = 96;
            const int dateW = 90;
            const int placesW = 62;
            const int phaseW = 144;
            const int statusW = 118;

            int flexible = width - (numberW + dateW + placesW + phaseW + statusW);
            if (flexible < 330) flexible = 330;

            int contractor = (int)Math.Round(flexible * 0.50);
            int carrier = (int)Math.Round(flexible * 0.24);
            int address = flexible - contractor - carrier;

            SetColumnWidth("Номер", numberW);
            SetColumnWidth("Дата", dateW);
            SetColumnWidth("Контрагент", contractor);
            SetColumnWidth("Перевозчик", carrier);
            SetColumnWidth("АдресДоставки", address);
            SetColumnWidth("Мест", placesW);
            SetColumnWidth("Фаза", phaseW);
            SetColumnWidth("Статус", statusW);
        }

        private void SetColumnWidth(string columnName, int width)
        {
            if (!gridDocuments.Columns.Contains(columnName)) return;

            var col = gridDocuments.Columns[columnName];
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.MinimumWidth = 20;
            col.Width = width;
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
                UiMessageBox.Show(this, "Выберите документ в списке.",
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
                UiMessageBox.Show(this, "Выберите документ для приёмки.", "Приёмка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string action = ShowAcceptanceActionDialog(doc);
            if (string.IsNullOrEmpty(action)) return;

            var now = DateTime.Now;
            var defaultArrival = now.AddMinutes(-15);
            var defaultDeparture = now.AddMinutes(5);
            var data = new T3XmlBuilder.AcceptanceData
            {
                Action = action,
                ArrivalDateTime = defaultArrival,
                DepartureDateTime = defaultDeparture,
                AcceptanceDateTime = now,
                AcceptedPackages = 0,
                AcceptedGrossWeight = 0m,
                StateComment = "ОК"
            };

            bool askPackages = action == T3XmlBuilder.ActionPartial;

            // Для расчёта массы при частичной приёмке нужны исходные места и вес
            // из Т1. Если в кэше документа их нет — пробуем прочитать из XML Т1.
            int basePackages = doc.PackageCount ?? 0;
            decimal baseGrossWeight = doc.GrossWeight ?? 0m;
            if (askPackages && (basePackages <= 0 || baseGrossWeight <= 0m))
            {
                try
                {
                    var t1 = await Program.AppServices.DocumentService
                        .GetT1DataFromCacheAsync(doc.Id);
                    if (t1 != null)
                    {
                        if (basePackages <= 0 && t1.PackageCount > 0)
                            basePackages = t1.PackageCount;
                        if (baseGrossWeight <= 0m && t1.GrossWeight > 0m)
                            baseGrossWeight = t1.GrossWeight;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Не удалось прочитать Т1 для расчёта массы: {ex.Message}");
                }
            }

            if (!ShowAcceptanceDataDialog(doc, askPackages, basePackages,
                    baseGrossWeight, defaultArrival, defaultDeparture, now, data))
                return;

            string thumbprint = Program.AppServices.SettingsService
                .Current.CertificateThumbprint;

            if (string.IsNullOrWhiteSpace(thumbprint))
            {
                UiMessageBox.Show(this, "В настройках не выбран сертификат.",
                    "Приёмка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetBusy(true, $"Приёмка груза №{doc.Number}...");
                Logger.Info($"--- Приемка: {doc.Id}, действие={T3XmlBuilder.GetActionDisplayName(action)} ({action}), " +
                            $"прибытие={data.ArrivalDateTime:dd.MM.yyyy HH:mm}, " +
                            $"убытие={data.DepartureDateTime:dd.MM.yyyy HH:mm} ---");

                await Program.AppServices.DocumentService.AcceptCargoAsync(
                    doc.Id, thumbprint, action, comment: null, acceptanceData: data);

                UiMessageBox.Show(this,
                    $"Приёмка выполнена: {T3XmlBuilder.GetActionDisplayName(action)}",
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

        /// <summary>
        /// Готовит тёмное модальное окно с карточкой внутри для диалогов приёмки.
        /// </summary>
        private static RoundedPanel PrepareDialogForm(Form dlg, string title, Size clientSize)
        {
            dlg.Text = title;
            dlg.BackColor = UiTheme.Window;
            dlg.ClientSize = clientSize;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.ShowInTaskbar = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.Font = UiTheme.BodyFont;
            dlg.AutoScaleMode = AutoScaleMode.None;
            dlg.Padding = new Padding(12);
            UiTheme.EnableDarkTitleBar(dlg);

            var card = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                FillColor = UiTheme.Card,
                BorderColor = UiTheme.Border,
                BorderThickness = 1,
                CornerRadius = 12
            };
            dlg.Controls.Add(card);
            return card;
        }

        private string ShowAcceptanceActionDialog(DocumentEntity doc)
        {
            const int clientW = 430;
            const int clientH = 226;
            const int cardW = clientW - 24;

            using (var dlg = new Form())
            {
                var card = PrepareDialogForm(dlg,
                    $"Результат приёмки по №{doc.Number}", new Size(clientW, clientH));

                var lbl = UiTheme.MakeLabel("Выберите действие:", UiTheme.TextSecondary,
                    UiTheme.Card, UiTheme.BodyFont);
                lbl.Location = new Point(20, 18);

                var rbOk = new UiRadioButton
                {
                    Text = T3XmlBuilder.ActionFullDisplay,
                    Checked = true,
                    Location = new Point(20, 58),
                    BackColor = UiTheme.Card,
                    ForeColor = UiTheme.Text,
                    Font = UiTheme.BodyFont
                };
                var rbPart = new UiRadioButton
                {
                    Text = T3XmlBuilder.ActionPartialDisplay,
                    Location = new Point(20, 90),
                    BackColor = UiTheme.Card,
                    ForeColor = UiTheme.Text,
                    Font = UiTheme.BodyFont
                };

                var btnOk = new UiButton
                {
                    Text = "Продолжить",
                    Kind = UiButtonKind.Primary,
                    DialogResult = DialogResult.OK,
                    Size = new Size(130, 36),
                    Location = new Point(cardW - 20 - 130, 148)
                };
                var btnCancel = new UiButton
                {
                    Text = "Отмена",
                    Kind = UiButtonKind.Secondary,
                    DialogResult = DialogResult.Cancel,
                    Size = new Size(110, 36),
                    Location = new Point(cardW - 20 - 130 - 10 - 110, 148)
                };

                card.Controls.AddRange(new Control[] { lbl, rbOk, rbPart, btnOk, btnCancel });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return null;
                return rbOk.Checked
                    ? T3XmlBuilder.ActionFull
                    : T3XmlBuilder.ActionPartial;
            }
        }

        private bool ShowAcceptanceDataDialog(DocumentEntity doc, bool askPackages,
            int basePackages, decimal baseGrossWeight,
            DateTime defaultArrival, DateTime defaultDeparture, DateTime acceptanceTime,
            T3XmlBuilder.AcceptanceData data)
        {
            int clientW = 540;
            int clientH = askPackages ? 396 : 196;
            int cardW = clientW - 24;
            int cardH = clientH - 24;

            using (var dlg = new Form())
            {
                var card = PrepareDialogForm(dlg, "Фактические данные приёмки",
                    new Size(clientW, clientH));

                var lblArr = UiTheme.MakeLabel("Факт. прибытие ТС:", UiTheme.TextSecondary,
                    UiTheme.Card, UiTheme.SmallFont);
                lblArr.Location = new Point(20, 26);
                var txtArr = new UiTextBox
                {
                    Location = new Point(190, 16),
                    Size = new Size(cardW - 190 - 20, 34),
                    Text = defaultArrival.ToString("dd.MM.yyyy HH:mm")
                };

                var lblDep = UiTheme.MakeLabel("Факт. убытие ТС:", UiTheme.TextSecondary,
                    UiTheme.Card, UiTheme.SmallFont);
                lblDep.Location = new Point(20, 70);
                var txtDep = new UiTextBox
                {
                    Location = new Point(190, 60),
                    Size = new Size(cardW - 190 - 20, 34),
                    Text = defaultDeparture.ToString("dd.MM.yyyy HH:mm")
                };

                var lblFormat = UiTheme.MakeLabel("Формат даты и времени: дд.мм.гггг чч:мм",
                    UiTheme.TextMuted, UiTheme.Card, UiTheme.SmallFont);
                lblFormat.Location = new Point(20, 100);

                int y = 128;
                UiNumberField numPackages = null;
                UiNumberField numGross = null;
                UiTextBox txtState = null;

                if (askPackages)
                {
                    var lblPackages = UiTheme.MakeLabel("Принято мест:", UiTheme.TextSecondary,
                        UiTheme.Card, UiTheme.SmallFont);
                    lblPackages.Location = new Point(20, y + 8);
                    numPackages = new UiNumberField
                    {
                        Location = new Point(190, y),
                        Size = new Size(140, 32),
                        Minimum = 0,
                        Maximum = 100000,
                        Value = Math.Max(0, Math.Min(100000, basePackages))
                    };
                    y += 44;

                    var lblGross = UiTheme.MakeLabel("Вес брутто, кг:", UiTheme.TextSecondary,
                        UiTheme.Card, UiTheme.SmallFont);
                    lblGross.Location = new Point(20, y + 8);
                    numGross = new UiNumberField
                    {
                        Location = new Point(190, y),
                        Size = new Size(160, 32),
                        Minimum = 0,
                        Maximum = 1000000,
                        DecimalPlaces = 3,
                        Value = Math.Max(0m, Math.Min(1000000m,
                            Math.Round(baseGrossWeight, 3)))
                    };

                    // При изменении количества принятых мест предлагаем вес брутто
                    // пропорционально количеству мест (пользователь может исправить вручную).
                    if (basePackages > 0 && baseGrossWeight > 0m)
                    {
                        numPackages.ValueChanged += (s, ev) =>
                        {
                            decimal calculated = Math.Round(
                                baseGrossWeight * numPackages.Value / basePackages, 3);
                            if (calculated < numGross.Minimum)
                                calculated = numGross.Minimum;
                            if (calculated > numGross.Maximum)
                                calculated = numGross.Maximum;
                            numGross.Value = calculated;
                        };
                    }
                    y += 44;

                    var lblState = UiTheme.MakeLabel("Состояние:", UiTheme.TextSecondary,
                        UiTheme.Card, UiTheme.SmallFont);
                    lblState.Location = new Point(20, y + 8);
                    txtState = new UiTextBox
                    {
                        Location = new Point(190, y),
                        Size = new Size(cardW - 190 - 20, 64),
                        Multiline = true,
                        Text = "Принято частично"
                    };

                    card.Controls.Add(lblPackages);
                    card.Controls.Add(numPackages);
                    card.Controls.Add(lblGross);
                    card.Controls.Add(numGross);
                    card.Controls.Add(lblState);
                    card.Controls.Add(txtState);
                }

                int btnY = cardH - 18 - 36;
                var btnOk = new UiButton
                {
                    Text = "OK",
                    Kind = UiButtonKind.Primary,
                    Size = new Size(110, 36),
                    Location = new Point(cardW - 20 - 110, btnY)
                };
                var btnCancel = new UiButton
                {
                    Text = "Отмена",
                    Kind = UiButtonKind.Secondary,
                    DialogResult = DialogResult.Cancel,
                    Size = new Size(100, 36),
                    Location = new Point(cardW - 20 - 110 - 10 - 100, btnY)
                };

                btnOk.Click += (s, ev) =>
                {
                    if (!TryParseLocalDateTime(txtArr.Text, out DateTime arrival))
                    {
                        UiMessageBox.Show(dlg,
                            "Некорректное время прибытия.\nУкажите дату и время в формате дд.мм.гггг чч:мм.",
                            "Приёмка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtArr.Inner.Focus();
                        return;
                    }
                    if (!TryParseLocalDateTime(txtDep.Text, out DateTime departure))
                    {
                        UiMessageBox.Show(dlg,
                            "Некорректное время убытия.\nУкажите дату и время в формате дд.мм.гггг чч:мм.",
                            "Приёмка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDep.Inner.Focus();
                        return;
                    }
                    if (departure < arrival)
                    {
                        UiMessageBox.Show(dlg,
                            "Время убытия не может быть раньше времени прибытия.",
                            "Приёмка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDep.Inner.Focus();
                        return;
                    }

                    data.ArrivalDateTime = arrival;
                    data.DepartureDateTime = departure;
                    data.AcceptanceDateTime = acceptanceTime;

                    if (askPackages)
                    {
                        data.AcceptedPackages = (int)numPackages.Value;
                        data.AcceptedGrossWeight = numGross.Value;
                        data.StateComment = string.IsNullOrWhiteSpace(txtState.Text)
                            ? "ОК"
                            : txtState.Text.Trim();
                    }

                    dlg.DialogResult = DialogResult.OK;
                };

                card.Controls.Add(lblArr);
                card.Controls.Add(txtArr);
                card.Controls.Add(lblDep);
                card.Controls.Add(txtDep);
                card.Controls.Add(lblFormat);
                card.Controls.Add(btnOk);
                card.Controls.Add(btnCancel);

                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                return dlg.ShowDialog(this) == DialogResult.OK;
            }
        }

        private static bool TryParseLocalDateTime(string text, out DateTime value)
        {
            value = default(DateTime);
            if (string.IsNullOrWhiteSpace(text)) return false;

            string trimmed = text.Trim();
            string[] formats =
            {
                "dd.MM.yyyy HH:mm", "dd.MM.yyyy H:mm",
                "dd.MM.yyyy HH:mm:ss", "d.M.yyyy H:mm",
                "dd.MM.yyyy", "d.M.yyyy"
            };
            var ru = CultureInfo.GetCultureInfo("ru-RU");
            if (DateTime.TryParseExact(trimmed, formats, ru,
                    DateTimeStyles.AssumeLocal, out value))
                return true;
            return DateTime.TryParse(trimmed, ru, DateTimeStyles.AssumeLocal, out value);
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
        // Переключение темы
        // ================================================================

        private void UpdateThemeButton()
        {
            if (btnTheme == null) return;

            btnTheme.Glyph = UiTheme.IsDark ? UiTheme.GlyphSun : UiTheme.GlyphMoon;
            btnTheme.Text = UiTheme.IsDark ? "Светлая тема" : "Тёмная тема";
        }

        private async void btnTheme_Click(object sender, EventArgs e)
        {
            bool dark = !UiTheme.IsDark;
            Logger.Info($"--- Переключение темы: {(dark ? "тёмная" : "светлая")} ---");

            UiTheme.SetTheme(dark);
            UpdateThemeButton();

            try
            {
                await Program.AppServices.SettingsService.SaveThemeAsync(dark);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось сохранить тему: {ex.Message}");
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

            UiMessageBox.Show(this,
                $"{title}:\n{ex.Message}\n\n" +
                $"Подробности смотрите в логе:\n{Logger.CurrentLogPath}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
