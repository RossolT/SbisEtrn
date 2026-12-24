namespace SbisEtrn.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // ---- Сайдбар / фильтры ----
        private RoundedPanel sidebar;
        private UiLogo logoTile;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Panel sidebarDivider;
        private System.Windows.Forms.Label lblFilterCaption;
        private System.Windows.Forms.Label lblOrgCaption;
        private UiComboBox cmbOrganization;
        private System.Windows.Forms.Label lblPeriodCaption;
        private UiDateField dtpFrom;
        private UiDateField dtpTo;
        private System.Windows.Forms.Label lblAddressCaption;
        private UiTextBox txtDeliveryAddress;
        private UiCheckBox chkRememberFilter;
        private UiCheckBox chkOnlyAwaiting;
        private UiButton btnSearch;
        private System.Windows.Forms.Label lblServiceCaption;
        private UiButton btnDetails;
        private UiButton btnSettings;
        private UiButton btnTheme;
        private RoundedPanel statsCard;
        private System.Windows.Forms.Label lblStatsCaption;
        private System.Windows.Forms.Label lblDocCount;
        private System.Windows.Forms.Label lblAwaitingCount;

        // ---- Основная область ----
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel topBar;
        private RoundedPanel tabPill;
        private System.Windows.Forms.Label lblTabIcon;
        private System.Windows.Forms.Label lblTabText;
        private System.Windows.Forms.Label lblUpdated;
        private UiButton btnSync;
        private RoundedPanel cardPanel;
        private System.Windows.Forms.Panel cardHeader;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardCount;
        private UiButton btnAccept;
        private System.Windows.Forms.DataGridView gridDocuments;
        private System.Windows.Forms.Panel statusBar;
        private System.Windows.Forms.Label lblStatus;
        private UiMarqueeBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _autoSyncTimer?.Dispose();
                _syncLock?.Dispose();
                _appIcon?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statusBar = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new UiMarqueeBar();

            this.sidebar = new RoundedPanel();
            this.logoTile = new UiLogo();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.sidebarDivider = new System.Windows.Forms.Panel();
            this.lblFilterCaption = new System.Windows.Forms.Label();
            this.lblOrgCaption = new System.Windows.Forms.Label();
            this.cmbOrganization = new UiComboBox();
            this.lblPeriodCaption = new System.Windows.Forms.Label();
            this.dtpFrom = new UiDateField();
            this.dtpTo = new UiDateField();
            this.lblAddressCaption = new System.Windows.Forms.Label();
            this.txtDeliveryAddress = new UiTextBox();
            this.chkRememberFilter = new UiCheckBox();
            this.chkOnlyAwaiting = new UiCheckBox();
            this.btnSearch = new UiButton();
            this.lblServiceCaption = new System.Windows.Forms.Label();
            this.btnDetails = new UiButton();
            this.btnSettings = new UiButton();
            this.btnTheme = new UiButton();
            this.statsCard = new RoundedPanel();
            this.lblStatsCaption = new System.Windows.Forms.Label();
            this.lblDocCount = new System.Windows.Forms.Label();
            this.lblAwaitingCount = new System.Windows.Forms.Label();

            this.mainPanel = new System.Windows.Forms.Panel();
            this.topBar = new System.Windows.Forms.Panel();
            this.tabPill = new RoundedPanel();
            this.lblTabIcon = new System.Windows.Forms.Label();
            this.lblTabText = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            this.btnSync = new UiButton();
            this.cardPanel = new RoundedPanel();
            this.cardHeader = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardCount = new System.Windows.Forms.Label();
            this.btnAccept = new UiButton();
            this.gridDocuments = new System.Windows.Forms.DataGridView();

            this.statusBar.SuspendLayout();
            this.sidebar.SuspendLayout();
            this.statsCard.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.topBar.SuspendLayout();
            this.tabPill.SuspendLayout();
            this.cardPanel.SuspendLayout();
            this.cardHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).BeginInit();
            this.SuspendLayout();

            // ================================================================
            // Статус-бар (внизу окна)
            // ================================================================
            this.statusBar.BackColor = UiTheme.Window;
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusBar.Location = new System.Drawing.Point(14, 844);
            this.statusBar.Name = "statusBar";
            this.statusBar.Size = new System.Drawing.Size(1412, 26);
            this.statusBar.TabIndex = 2;

            this.progressBar.Dock = System.Windows.Forms.DockStyle.Right;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(150, 26);
            this.progressBar.Visible = false;

            this.lblStatus.AutoSize = false;
            this.lblStatus.BackColor = UiTheme.Window;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = UiTheme.SmallFont;
            this.lblStatus.ForeColor = UiTheme.TextMuted;
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1262, 26);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Готов";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.UseMnemonic = false;

            this.statusBar.Controls.Add(this.lblStatus);
            this.statusBar.Controls.Add(this.progressBar);

            // ================================================================
            // Сайдбар
            // ================================================================
            this.sidebar.BorderColor = UiTheme.Border;
            this.sidebar.BorderThickness = 1;
            this.sidebar.CornerRadius = 14;
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.FillColor = UiTheme.Sidebar;
            this.sidebar.Location = new System.Drawing.Point(14, 12);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(300, 832);
            this.sidebar.TabIndex = 0;

            // Логотип и название
            this.logoTile.Location = new System.Drawing.Point(18, 18);
            this.logoTile.Name = "logoTile";
            this.logoTile.Size = new System.Drawing.Size(42, 42);
            this.logoTile.TabIndex = 0;

            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.BackColor = UiTheme.Sidebar;
            this.lblAppTitle.Font = UiTheme.TitleFont;
            this.lblAppTitle.ForeColor = UiTheme.Text;
            this.lblAppTitle.Location = new System.Drawing.Point(72, 17);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Text = "SbisEtrn";
            this.lblAppTitle.UseMnemonic = false;

            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.BackColor = UiTheme.Sidebar;
            this.lblAppSubtitle.Font = UiTheme.SmallFont;
            this.lblAppSubtitle.ForeColor = UiTheme.TextMuted;
            this.lblAppSubtitle.Location = new System.Drawing.Point(73, 41);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Text = "Входящие ЭТрН";
            this.lblAppSubtitle.UseMnemonic = false;

            this.lblVersion.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblVersion.AutoSize = false;
            this.lblVersion.BackColor = UiTheme.Sidebar;
            this.lblVersion.Font = UiTheme.SmallFont;
            this.lblVersion.ForeColor = UiTheme.TextMuted;
            this.lblVersion.Location = new System.Drawing.Point(208, 20);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(74, 20);
            this.lblVersion.TabIndex = 0;
            this.lblVersion.Text = UiTheme.AppVersion;
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblVersion.UseMnemonic = false;

            this.sidebarDivider.BackColor = UiTheme.Border;
            this.sidebarDivider.Location = new System.Drawing.Point(18, 76);
            this.sidebarDivider.Name = "sidebarDivider";
            this.sidebarDivider.Size = new System.Drawing.Size(264, 1);

            // Секция «Фильтры»
            this.lblFilterCaption.AutoSize = true;
            this.lblFilterCaption.BackColor = UiTheme.Sidebar;
            this.lblFilterCaption.Font = UiTheme.CaptionFont;
            this.lblFilterCaption.ForeColor = UiTheme.TextMuted;
            this.lblFilterCaption.Location = new System.Drawing.Point(18, 92);
            this.lblFilterCaption.Name = "lblFilterCaption";
            this.lblFilterCaption.Text = "ФИЛЬТРЫ";
            this.lblFilterCaption.UseMnemonic = false;

            this.lblOrgCaption.AutoSize = true;
            this.lblOrgCaption.BackColor = UiTheme.Sidebar;
            this.lblOrgCaption.Font = UiTheme.SmallFont;
            this.lblOrgCaption.ForeColor = UiTheme.TextSecondary;
            this.lblOrgCaption.Location = new System.Drawing.Point(18, 118);
            this.lblOrgCaption.Name = "lblOrgCaption";
            this.lblOrgCaption.Text = "Организация";
            this.lblOrgCaption.UseMnemonic = false;

            this.cmbOrganization.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.cmbOrganization.Location = new System.Drawing.Point(18, 136);
            this.cmbOrganization.Name = "cmbOrganization";
            this.cmbOrganization.Size = new System.Drawing.Size(264, 30);
            this.cmbOrganization.TabIndex = 1;
            this.cmbOrganization.SelectedIndexChanged +=
                new System.EventHandler(this.cmbOrganization_SelectedIndexChanged);

            this.lblPeriodCaption.AutoSize = true;
            this.lblPeriodCaption.BackColor = UiTheme.Sidebar;
            this.lblPeriodCaption.Font = UiTheme.SmallFont;
            this.lblPeriodCaption.ForeColor = UiTheme.TextSecondary;
            this.lblPeriodCaption.Location = new System.Drawing.Point(18, 180);
            this.lblPeriodCaption.Name = "lblPeriodCaption";
            this.lblPeriodCaption.Text = "Период";
            this.lblPeriodCaption.UseMnemonic = false;

            this.dtpFrom.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left;
            this.dtpFrom.Location = new System.Drawing.Point(18, 198);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Prefix = "с ";
            this.dtpFrom.Size = new System.Drawing.Size(128, 32);
            this.dtpFrom.TabIndex = 2;

            this.dtpTo.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left;
            this.dtpTo.Location = new System.Drawing.Point(154, 198);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Prefix = "по ";
            this.dtpTo.Size = new System.Drawing.Size(128, 32);
            this.dtpTo.TabIndex = 3;

            this.lblAddressCaption.AutoSize = true;
            this.lblAddressCaption.BackColor = UiTheme.Sidebar;
            this.lblAddressCaption.Font = UiTheme.SmallFont;
            this.lblAddressCaption.ForeColor = UiTheme.TextSecondary;
            this.lblAddressCaption.Location = new System.Drawing.Point(18, 242);
            this.lblAddressCaption.Name = "lblAddressCaption";
            this.lblAddressCaption.Text = "Адрес доставки";
            this.lblAddressCaption.UseMnemonic = false;

            this.txtDeliveryAddress.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.txtDeliveryAddress.Location = new System.Drawing.Point(18, 260);
            this.txtDeliveryAddress.Name = "txtDeliveryAddress";
            this.txtDeliveryAddress.Size = new System.Drawing.Size(264, 32);
            this.txtDeliveryAddress.TabIndex = 4;

            this.chkRememberFilter.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left;
            this.chkRememberFilter.BackColor = UiTheme.Sidebar;
            this.chkRememberFilter.Checked = false;
            this.chkRememberFilter.ForeColor = UiTheme.TextSecondary;
            this.chkRememberFilter.Location = new System.Drawing.Point(18, 306);
            this.chkRememberFilter.Name = "chkRememberFilter";
            this.chkRememberFilter.Size = new System.Drawing.Size(168, 22);
            this.chkRememberFilter.TabIndex = 5;
            this.chkRememberFilter.Text = "Запомнить фильтр";
            this.chkRememberFilter.UseMnemonic = false;

            this.chkOnlyAwaiting.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left;
            this.chkOnlyAwaiting.BackColor = UiTheme.Sidebar;
            this.chkOnlyAwaiting.Checked = false;
            this.chkOnlyAwaiting.ForeColor = UiTheme.TextSecondary;
            this.chkOnlyAwaiting.Location = new System.Drawing.Point(18, 334);
            this.chkOnlyAwaiting.Name = "chkOnlyAwaiting";
            this.chkOnlyAwaiting.Size = new System.Drawing.Size(191, 22);
            this.chkOnlyAwaiting.TabIndex = 6;
            this.chkOnlyAwaiting.Text = "Только ожидающие";
            this.chkOnlyAwaiting.UseMnemonic = false;
            this.chkOnlyAwaiting.CheckedChanged +=
                new System.EventHandler(this.chkOnlyAwaiting_CheckedChanged);

            this.btnSearch.AlignLeft = false;
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSearch.Font = UiTheme.BodyBold;
            this.btnSearch.Glyph = UiTheme.GlyphSearch;
            this.btnSearch.Kind = UiButtonKind.Primary;
            this.btnSearch.Location = new System.Drawing.Point(18, 378);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(264, 38);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Найти";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // Секция «Сервис»
            this.lblServiceCaption.AutoSize = true;
            this.lblServiceCaption.BackColor = UiTheme.Sidebar;
            this.lblServiceCaption.Font = UiTheme.CaptionFont;
            this.lblServiceCaption.ForeColor = UiTheme.TextMuted;
            this.lblServiceCaption.Location = new System.Drawing.Point(18, 442);
            this.lblServiceCaption.Name = "lblServiceCaption";
            this.lblServiceCaption.Text = "СЕРВИС";
            this.lblServiceCaption.UseMnemonic = false;

            this.btnDetails.AlignLeft = true;
            this.btnDetails.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnDetails.Glyph = UiTheme.GlyphDetails;
            this.btnDetails.Kind = UiButtonKind.Ghost;
            this.btnDetails.Location = new System.Drawing.Point(18, 464);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(264, 36);
            this.btnDetails.TabIndex = 8;
            this.btnDetails.Text = "Просмотр деталей";
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);

            this.btnSettings.AlignLeft = true;
            this.btnSettings.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSettings.Glyph = UiTheme.GlyphSettings;
            this.btnSettings.Kind = UiButtonKind.Ghost;
            this.btnSettings.Location = new System.Drawing.Point(18, 504);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(264, 36);
            this.btnSettings.TabIndex = 9;
            this.btnSettings.Text = "Настройки";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            this.btnTheme.AlignLeft = true;
            this.btnTheme.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnTheme.Glyph = UiTheme.GlyphSun;
            this.btnTheme.Kind = UiButtonKind.Ghost;
            this.btnTheme.Location = new System.Drawing.Point(18, 544);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(264, 36);
            this.btnTheme.TabIndex = 10;
            this.btnTheme.Text = "Светлая тема";
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);

            // Карточка со сводкой внизу сайдбара
            var statsFill = UiTheme.StatsCard;
            this.statsCard.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.statsCard.BorderColor = UiTheme.Border;
            this.statsCard.BorderThickness = 1;
            this.statsCard.CornerRadius = 12;
            this.statsCard.FillColor = statsFill;
            this.statsCard.Location = new System.Drawing.Point(18, 706);
            this.statsCard.Name = "statsCard";
            this.statsCard.Size = new System.Drawing.Size(264, 108);
            this.statsCard.TabIndex = 11;

            this.lblStatsCaption.AutoSize = true;
            this.lblStatsCaption.BackColor = statsFill;
            this.lblStatsCaption.Font = UiTheme.CaptionFont;
            this.lblStatsCaption.ForeColor = UiTheme.TextMuted;
            this.lblStatsCaption.Location = new System.Drawing.Point(14, 14);
            this.lblStatsCaption.Name = "lblStatsCaption";
            this.lblStatsCaption.Text = "В СПИСКЕ";
            this.lblStatsCaption.UseMnemonic = false;

            this.lblDocCount.AutoSize = true;
            this.lblDocCount.BackColor = statsFill;
            this.lblDocCount.Font = UiTheme.HeadingFont;
            this.lblDocCount.ForeColor = UiTheme.Text;
            this.lblDocCount.Location = new System.Drawing.Point(14, 36);
            this.lblDocCount.Name = "lblDocCount";
            this.lblDocCount.Text = "0 накладных";
            this.lblDocCount.UseMnemonic = false;

            this.lblAwaitingCount.AutoSize = true;
            this.lblAwaitingCount.BackColor = statsFill;
            this.lblAwaitingCount.Font = UiTheme.SmallFont;
            this.lblAwaitingCount.ForeColor = UiTheme.TextSecondary;
            this.lblAwaitingCount.Location = new System.Drawing.Point(14, 70);
            this.lblAwaitingCount.Name = "lblAwaitingCount";
            this.lblAwaitingCount.Text = "Ожидают приёмки: 0";
            this.lblAwaitingCount.UseMnemonic = false;

            this.statsCard.Controls.Add(this.lblStatsCaption);
            this.statsCard.Controls.Add(this.lblDocCount);
            this.statsCard.Controls.Add(this.lblAwaitingCount);

            this.sidebar.Controls.Add(this.logoTile);
            this.sidebar.Controls.Add(this.lblAppTitle);
            this.sidebar.Controls.Add(this.lblAppSubtitle);
            this.sidebar.Controls.Add(this.lblVersion);
            this.sidebar.Controls.Add(this.sidebarDivider);
            this.sidebar.Controls.Add(this.lblFilterCaption);
            this.sidebar.Controls.Add(this.lblOrgCaption);
            this.sidebar.Controls.Add(this.cmbOrganization);
            this.sidebar.Controls.Add(this.lblPeriodCaption);
            this.sidebar.Controls.Add(this.dtpFrom);
            this.sidebar.Controls.Add(this.dtpTo);
            this.sidebar.Controls.Add(this.lblAddressCaption);
            this.sidebar.Controls.Add(this.txtDeliveryAddress);
            this.sidebar.Controls.Add(this.chkRememberFilter);
            this.sidebar.Controls.Add(this.chkOnlyAwaiting);
            this.sidebar.Controls.Add(this.btnSearch);
            this.sidebar.Controls.Add(this.lblServiceCaption);
            this.sidebar.Controls.Add(this.btnDetails);
            this.sidebar.Controls.Add(this.btnSettings);
            this.sidebar.Controls.Add(this.btnTheme);
            this.sidebar.Controls.Add(this.statsCard);

            // ================================================================
            // Основная область
            // ================================================================
            this.mainPanel.BackColor = UiTheme.Window;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(314, 12);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.mainPanel.Size = new System.Drawing.Size(1112, 832);
            this.mainPanel.TabIndex = 1;

            // Верхняя полоса
            this.topBar.BackColor = UiTheme.Window;
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(14, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1098, 54);
            this.topBar.TabIndex = 0;

            var tabFill = UiTheme.TabPillFill;
            var tabBorder = UiTheme.TabPillBorder;
            this.tabPill.BorderColor = tabBorder;
            this.tabPill.BorderThickness = 1;
            this.tabPill.CornerRadius = 10;
            this.tabPill.FillColor = tabFill;
            this.tabPill.Location = new System.Drawing.Point(0, 8);
            this.tabPill.Name = "tabPill";
            this.tabPill.Size = new System.Drawing.Size(220, 34);
            this.tabPill.TabIndex = 0;

            this.lblTabIcon.AutoSize = false;
            this.lblTabIcon.BackColor = tabFill;
            this.lblTabIcon.Font = UiTheme.IconFontSmall;
            this.lblTabIcon.ForeColor = UiTheme.Info;
            this.lblTabIcon.Location = new System.Drawing.Point(12, 2);
            this.lblTabIcon.Name = "lblTabIcon";
            this.lblTabIcon.Size = new System.Drawing.Size(20, 30);
            this.lblTabIcon.TabIndex = 0;
            this.lblTabIcon.Text = UiTheme.GlyphDocument;
            this.lblTabIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTabText.AutoSize = false;
            this.lblTabText.BackColor = tabFill;
            this.lblTabText.Font = UiTheme.BodyBold;
            this.lblTabText.ForeColor = UiTheme.Text;
            this.lblTabText.Location = new System.Drawing.Point(36, 2);
            this.lblTabText.Name = "lblTabText";
            this.lblTabText.Size = new System.Drawing.Size(176, 30);
            this.lblTabText.TabIndex = 1;
            this.lblTabText.Text = "Входящие накладные";
            this.lblTabText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTabText.UseMnemonic = false;

            this.tabPill.Controls.Add(this.lblTabIcon);
            this.tabPill.Controls.Add(this.lblTabText);

            this.lblUpdated.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblUpdated.AutoSize = false;
            this.lblUpdated.BackColor = UiTheme.Window;
            this.lblUpdated.Font = UiTheme.SmallFont;
            this.lblUpdated.ForeColor = UiTheme.TextMuted;
            this.lblUpdated.Location = new System.Drawing.Point(732, 8);
            this.lblUpdated.Name = "lblUpdated";
            this.lblUpdated.Size = new System.Drawing.Size(220, 34);
            this.lblUpdated.TabIndex = 1;
            this.lblUpdated.Text = "Обновлено: —";
            this.lblUpdated.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUpdated.UseMnemonic = false;

            this.btnSync.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSync.Glyph = UiTheme.GlyphRefresh;
            this.btnSync.Kind = UiButtonKind.Secondary;
            this.btnSync.Location = new System.Drawing.Point(962, 8);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(136, 34);
            this.btnSync.TabIndex = 2;
            this.btnSync.Text = "Обновить";
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);

            this.topBar.Controls.Add(this.tabPill);
            this.topBar.Controls.Add(this.lblUpdated);
            this.topBar.Controls.Add(this.btnSync);

            // Карточка со списком документов
            this.cardPanel.BorderColor = UiTheme.Border;
            this.cardPanel.BorderThickness = 1;
            this.cardPanel.CornerRadius = 14;
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel.FillColor = UiTheme.Card;
            this.cardPanel.Location = new System.Drawing.Point(14, 54);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.cardPanel.Size = new System.Drawing.Size(1098, 778);
            this.cardPanel.TabIndex = 1;

            this.cardHeader.BackColor = UiTheme.Card;
            this.cardHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardHeader.Location = new System.Drawing.Point(10, 8);
            this.cardHeader.Name = "cardHeader";
            this.cardHeader.Size = new System.Drawing.Size(1078, 54);
            this.cardHeader.TabIndex = 0;

            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.BackColor = UiTheme.Card;
            this.lblCardTitle.Font = UiTheme.HeadingFont;
            this.lblCardTitle.ForeColor = UiTheme.Text;
            this.lblCardTitle.Location = new System.Drawing.Point(4, 4);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Text = "Список накладных";
            this.lblCardTitle.UseMnemonic = false;

            this.lblCardCount.AutoSize = true;
            this.lblCardCount.BackColor = UiTheme.Card;
            this.lblCardCount.Font = UiTheme.SmallFont;
            this.lblCardCount.ForeColor = UiTheme.TextMuted;
            this.lblCardCount.Location = new System.Drawing.Point(5, 32);
            this.lblCardCount.Name = "lblCardCount";
            this.lblCardCount.Text = "0 документов";
            this.lblCardCount.UseMnemonic = false;

            this.btnAccept.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnAccept.Font = UiTheme.BodyBold;
            this.btnAccept.Glyph = UiTheme.GlyphAccept;
            this.btnAccept.Kind = UiButtonKind.Primary;
            this.btnAccept.Location = new System.Drawing.Point(918, 9);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(156, 36);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "Принять груз";
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);

            this.cardHeader.Controls.Add(this.lblCardTitle);
            this.cardHeader.Controls.Add(this.lblCardCount);
            this.cardHeader.Controls.Add(this.btnAccept);

            // Таблица документов
            this.gridDocuments.AllowUserToAddRows = false;
            this.gridDocuments.AllowUserToDeleteRows = false;
            this.gridDocuments.AllowUserToResizeRows = false;
            this.gridDocuments.AlternatingRowsDefaultCellStyle.BackColor = UiTheme.CardAlt;
            this.gridDocuments.AlternatingRowsDefaultCellStyle.ForeColor = UiTheme.Text;
            this.gridDocuments.AlternatingRowsDefaultCellStyle.SelectionBackColor = UiTheme.RowSelected;
            this.gridDocuments.AlternatingRowsDefaultCellStyle.SelectionForeColor = UiTheme.Text;
            this.gridDocuments.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridDocuments.BackgroundColor = UiTheme.Card;
            this.gridDocuments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDocuments.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridDocuments.ColumnHeadersBorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.GridHeaderBg;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Font = UiTheme.HeaderGridFont;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.TextMuted;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Padding =
                new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.gridDocuments.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UiTheme.GridHeaderBg;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.TextMuted;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.WrapMode =
                System.Windows.Forms.DataGridViewTriState.False;
            this.gridDocuments.ColumnHeadersHeight = 36;
            this.gridDocuments.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridDocuments.DefaultCellStyle.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.gridDocuments.DefaultCellStyle.BackColor = UiTheme.Card;
            this.gridDocuments.DefaultCellStyle.Font = UiTheme.BodyFont;
            this.gridDocuments.DefaultCellStyle.ForeColor = UiTheme.Text;
            this.gridDocuments.DefaultCellStyle.Padding =
                new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.gridDocuments.DefaultCellStyle.SelectionBackColor = UiTheme.RowSelected;
            this.gridDocuments.DefaultCellStyle.SelectionForeColor = UiTheme.Text;
            this.gridDocuments.DefaultCellStyle.WrapMode =
                System.Windows.Forms.DataGridViewTriState.False;
            this.gridDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDocuments.EnableHeadersVisualStyles = false;
            this.gridDocuments.GridColor = UiTheme.Card;
            this.gridDocuments.Location = new System.Drawing.Point(10, 62);
            this.gridDocuments.MultiSelect = false;
            this.gridDocuments.Name = "gridDocuments";
            this.gridDocuments.ReadOnly = true;
            this.gridDocuments.RowHeadersVisible = false;
            this.gridDocuments.RowTemplate.Height = 34;
            this.gridDocuments.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDocuments.ShowCellToolTips = true;
            this.gridDocuments.Size = new System.Drawing.Size(1078, 706);
            this.gridDocuments.TabIndex = 1;
            this.gridDocuments.CellDoubleClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.gridDocuments_CellDoubleClick);

            this.cardPanel.Controls.Add(this.gridDocuments);
            this.cardPanel.Controls.Add(this.cardHeader);

            this.mainPanel.Controls.Add(this.cardPanel);
            this.mainPanel.Controls.Add(this.topBar);

            // ================================================================
            // MainForm
            // ================================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = UiTheme.Window;
            this.ClientSize = new System.Drawing.Size(1440, 880);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.statusBar);
            this.Font = UiTheme.BodyFont;
            this.ForeColor = UiTheme.Text;
            this.MinimumSize = new System.Drawing.Size(1160, 760);
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(14, 12, 14, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SbisEtrn " + UiTheme.AppVersion + " — входящие транспортные накладные";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(
                this.MainForm_FormClosing);

            this.statusBar.ResumeLayout(false);
            this.statsCard.ResumeLayout(false);
            this.statsCard.PerformLayout();
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.tabPill.ResumeLayout(false);
            this.topBar.ResumeLayout(false);
            this.cardHeader.ResumeLayout(false);
            this.cardHeader.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
