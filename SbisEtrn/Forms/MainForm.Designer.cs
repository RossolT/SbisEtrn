namespace SbisEtrn.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblPeriodFrom;
        private System.Windows.Forms.Label lblPeriodTo;
        private System.Windows.Forms.Label lblDeliveryAddress;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.TextBox txtDeliveryAddress;
        private System.Windows.Forms.CheckBox chkRememberFilter;
        private System.Windows.Forms.CheckBox chkOnlyAwaiting;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSync;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.DataGridView gridDocuments;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;

        // Палитра в стиле СБИС
        private static readonly System.Drawing.Color SbisBackground = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SbisSurface = System.Drawing.Color.White;
        private static readonly System.Drawing.Color SbisPrimary = System.Drawing.Color.FromArgb(43, 121, 233);
        private static readonly System.Drawing.Color SbisPrimaryHover = System.Drawing.Color.FromArgb(30, 105, 214);
        private static readonly System.Drawing.Color SbisPrimarySoft = System.Drawing.Color.FromArgb(232, 240, 254);
        private static readonly System.Drawing.Color SbisBorder = System.Drawing.Color.FromArgb(224, 228, 235);
        private static readonly System.Drawing.Color SbisTextPrimary = System.Drawing.Color.FromArgb(31, 35, 40);
        private static readonly System.Drawing.Color SbisTextMuted = System.Drawing.Color.FromArgb(110, 118, 129);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPeriodFrom = new System.Windows.Forms.Label();
            this.lblPeriodTo = new System.Windows.Forms.Label();
            this.lblDeliveryAddress = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.txtDeliveryAddress = new System.Windows.Forms.TextBox();
            this.chkRememberFilter = new System.Windows.Forms.CheckBox();
            this.chkOnlyAwaiting = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSync = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.gridDocuments = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // ---------- Первая строка: период ----------
            this.lblPeriodFrom.AutoSize = true;
            this.lblPeriodFrom.ForeColor = SbisTextMuted;
            this.lblPeriodFrom.Location = new System.Drawing.Point(14, 20);
            this.lblPeriodFrom.Name = "lblPeriodFrom";
            this.lblPeriodFrom.Size = new System.Drawing.Size(78, 17);
            this.lblPeriodFrom.Text = "Период с:";

            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Location = new System.Drawing.Point(95, 16);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);

            this.lblPeriodTo.AutoSize = true;
            this.lblPeriodTo.ForeColor = SbisTextMuted;
            this.lblPeriodTo.Location = new System.Drawing.Point(235, 20);
            this.lblPeriodTo.Name = "lblPeriodTo";
            this.lblPeriodTo.Size = new System.Drawing.Size(27, 17);
            this.lblPeriodTo.Text = "по:";

            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Location = new System.Drawing.Point(270, 16);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 25);

            // ---------- Фильтр по адресу доставки ----------
            this.lblDeliveryAddress.AutoSize = true;
            this.lblDeliveryAddress.ForeColor = SbisTextMuted;
            this.lblDeliveryAddress.Location = new System.Drawing.Point(420, 20);
            this.lblDeliveryAddress.Name = "lblDeliveryAddress";
            this.lblDeliveryAddress.Size = new System.Drawing.Size(118, 17);
            this.lblDeliveryAddress.Text = "Адрес доставки:";

            this.txtDeliveryAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeliveryAddress.BackColor = SbisSurface;
            this.txtDeliveryAddress.ForeColor = SbisTextPrimary;
            this.txtDeliveryAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeliveryAddress.Location = new System.Drawing.Point(545, 16);
            this.txtDeliveryAddress.Name = "txtDeliveryAddress";
            this.txtDeliveryAddress.Size = new System.Drawing.Size(240, 25);

            // ---------- Чекбоксы ----------
            this.chkRememberFilter.AutoSize = true;
            this.chkRememberFilter.ForeColor = SbisTextPrimary;
            this.chkRememberFilter.Location = new System.Drawing.Point(805, 18);
            this.chkRememberFilter.Name = "chkRememberFilter";
            this.chkRememberFilter.Size = new System.Drawing.Size(148, 21);
            this.chkRememberFilter.Text = "Запомнить фильтр";

            this.chkOnlyAwaiting.AutoSize = true;
            this.chkOnlyAwaiting.ForeColor = SbisTextPrimary;
            this.chkOnlyAwaiting.Location = new System.Drawing.Point(960, 18);
            this.chkOnlyAwaiting.Name = "chkOnlyAwaiting";
            this.chkOnlyAwaiting.Size = new System.Drawing.Size(178, 21);
            this.chkOnlyAwaiting.Text = "Только ожидающие";
            this.chkOnlyAwaiting.CheckedChanged +=
                new System.EventHandler(this.chkOnlyAwaiting_CheckedChanged);

            // ---------- Кнопки ----------
            // btnSearch — primary
            this.btnSearch.BackColor = SbisPrimary;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseOverBackColor = SbisPrimaryHover;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Location = new System.Drawing.Point(1150, 14);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(96, 30);
            this.btnSearch.Text = "Найти";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnSync — secondary
            this.btnSync.BackColor = SbisSurface;
            this.btnSync.ForeColor = SbisTextPrimary;
            this.btnSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSync.FlatAppearance.BorderSize = 1;
            this.btnSync.FlatAppearance.BorderColor = SbisBorder;
            this.btnSync.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnSync.UseVisualStyleBackColor = false;
            this.btnSync.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSync.Location = new System.Drawing.Point(1254, 14);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(130, 30);
            this.btnSync.Text = "Обновить из API";
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);

            // ---------- DataGridView ----------
            this.gridDocuments.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.gridDocuments.Location = new System.Drawing.Point(16, 60);
            this.gridDocuments.Name = "gridDocuments";
            this.gridDocuments.Size = new System.Drawing.Size(1366, 620);
            this.gridDocuments.AllowUserToAddRows = false;
            this.gridDocuments.AllowUserToDeleteRows = false;
            this.gridDocuments.ReadOnly = true;
            this.gridDocuments.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDocuments.MultiSelect = false;
            this.gridDocuments.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Оформление сетки в стиле СБИС
            this.gridDocuments.BackgroundColor = SbisSurface;
            this.gridDocuments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDocuments.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridDocuments.GridColor = SbisBorder;
            this.gridDocuments.RowHeadersVisible = false;
            this.gridDocuments.AllowUserToResizeRows = false;
            this.gridDocuments.EnableHeadersVisualStyles = false;
            this.gridDocuments.ColumnHeadersBorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            // Шапка: чуть выше, крупнее и заметнее
            this.gridDocuments.ColumnHeadersHeight = 42;
            this.gridDocuments.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.BackColor = SbisBackground;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.SelectionBackColor = SbisBackground;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.ForeColor = SbisTextPrimary;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.SelectionForeColor = SbisTextPrimary;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.gridDocuments.ColumnHeadersDefaultCellStyle.Padding =
                new System.Windows.Forms.Padding(8, 0, 8, 0);

            // Ячейки
            this.gridDocuments.RowTemplate.Height = 40;
            this.gridDocuments.DefaultCellStyle.BackColor = SbisSurface;
            this.gridDocuments.DefaultCellStyle.ForeColor = SbisTextPrimary;
            this.gridDocuments.DefaultCellStyle.SelectionBackColor = SbisPrimarySoft;
            this.gridDocuments.DefaultCellStyle.SelectionForeColor = SbisPrimary;
            this.gridDocuments.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.gridDocuments.DefaultCellStyle.Padding =
                new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.gridDocuments.DefaultCellStyle.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;

            this.gridDocuments.CellDoubleClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.gridDocuments_CellDoubleClick);

            // ---------- Нижние кнопки ----------
            // btnDetails — secondary
            this.btnDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;
            this.btnDetails.BackColor = SbisSurface;
            this.btnDetails.ForeColor = SbisTextPrimary;
            this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetails.FlatAppearance.BorderSize = 1;
            this.btnDetails.FlatAppearance.BorderColor = SbisBorder;
            this.btnDetails.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnDetails.UseVisualStyleBackColor = false;
            this.btnDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetails.Location = new System.Drawing.Point(16, 692);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(170, 36);
            this.btnDetails.Text = "Просмотр деталей";
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);

            // btnAccept — primary
            this.btnAccept.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;
            this.btnAccept.BackColor = SbisPrimary;
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccept.FlatAppearance.BorderSize = 0;
            this.btnAccept.FlatAppearance.MouseOverBackColor = SbisPrimaryHover;
            this.btnAccept.UseVisualStyleBackColor = false;
            this.btnAccept.Font = new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnAccept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccept.Location = new System.Drawing.Point(196, 692);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(170, 36);
            this.btnAccept.Text = "Принять груз";
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);

            // btnSettings — secondary
            this.btnSettings.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSettings.BackColor = SbisSurface;
            this.btnSettings.ForeColor = SbisTextPrimary;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.FlatAppearance.BorderSize = 1;
            this.btnSettings.FlatAppearance.BorderColor = SbisBorder;
            this.btnSettings.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.Location = new System.Drawing.Point(1212, 692);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(170, 36);
            this.btnSettings.Text = "Настройки";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // ---------- StatusStrip с прогресс-баром ----------
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatus,
                this.progressBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 745);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1398, 24);
            this.statusStrip.TabIndex = 15;
            this.statusStrip.BackColor = SbisSurface;
            this.statusStrip.ForeColor = SbisTextMuted;
            this.statusStrip.SizingGrip = false;

            // lblStatus — растягивается на всё свободное место
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1220, 19);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Готов";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.ForeColor = SbisTextMuted;

            // progressBar — справа в статус-баре, скрыт по умолчанию
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(150, 18);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Visible = false;

            // ---------- MainForm ----------
            this.ClientSize = new System.Drawing.Size(1398, 769);
            this.Controls.Add(this.lblPeriodFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblPeriodTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblDeliveryAddress);
            this.Controls.Add(this.txtDeliveryAddress);
            this.Controls.Add(this.chkRememberFilter);
            this.Controls.Add(this.chkOnlyAwaiting);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnSync);
            this.Controls.Add(this.gridDocuments);
            this.Controls.Add(this.btnDetails);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.statusStrip);
            this.BackColor = SbisBackground;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "SbisEtrn — входящие транспортные накладные";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(
                this.MainForm_FormClosing);

            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}