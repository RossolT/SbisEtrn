namespace SbisEtrn.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private RoundedPanel card;
        private System.Windows.Forms.Label lblCert;
        private UiTextBox txtCertificate;
        private UiButton btnSelectCert;
        private System.Windows.Forms.Label lblUrl;
        private UiTextBox txtUrl;
        private System.Windows.Forms.Label lblTimeout;
        private UiNumberField numTimeout;
        private System.Windows.Forms.Label lblPeriod;
        private UiNumberField numPeriod;
        private System.Windows.Forms.Label lblAddress;
        private UiTextBox txtAddress;
        private UiCheckBox chkRemember;
        private UiButton btnSave;
        private UiButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.card = new RoundedPanel();
            this.lblCert = new System.Windows.Forms.Label();
            this.txtCertificate = new UiTextBox();
            this.btnSelectCert = new UiButton();
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new UiTextBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new UiNumberField();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.numPeriod = new UiNumberField();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new UiTextBox();
            this.chkRemember = new UiCheckBox();
            this.btnSave = new UiButton();
            this.btnCancel = new UiButton();

            this.card.SuspendLayout();
            this.SuspendLayout();

            // Заголовок
            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = UiTheme.Window;
            this.lblHeader.Font = UiTheme.TitleFont;
            this.lblHeader.ForeColor = UiTheme.Text;
            this.lblHeader.Location = new System.Drawing.Point(24, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Настройки";
            this.lblHeader.UseMnemonic = false;

            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.BackColor = UiTheme.Window;
            this.lblSubHeader.Font = UiTheme.SmallFont;
            this.lblSubHeader.ForeColor = UiTheme.TextMuted;
            this.lblSubHeader.Location = new System.Drawing.Point(25, 46);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Text = "Параметры подключения к СБИС и фильтры по умолчанию";
            this.lblSubHeader.UseMnemonic = false;

            // Карточка
            this.card.BorderColor = UiTheme.Border;
            this.card.BorderThickness = 1;
            this.card.CornerRadius = 14;
            this.card.FillColor = UiTheme.Card;
            this.card.Location = new System.Drawing.Point(20, 76);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(520, 344);
            this.card.TabIndex = 1;

            // Сертификат
            this.lblCert.AutoSize = true;
            this.lblCert.BackColor = UiTheme.Card;
            this.lblCert.Font = UiTheme.SmallFont;
            this.lblCert.ForeColor = UiTheme.TextSecondary;
            this.lblCert.Location = new System.Drawing.Point(20, 18);
            this.lblCert.Name = "lblCert";
            this.lblCert.Text = "Отпечаток сертификата:";
            this.lblCert.UseMnemonic = false;

            this.txtCertificate.Location = new System.Drawing.Point(20, 38);
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(372, 32);
            this.txtCertificate.TabIndex = 0;

            this.btnSelectCert.Glyph = UiTheme.GlyphFolder;
            this.btnSelectCert.Kind = UiButtonKind.Secondary;
            this.btnSelectCert.Location = new System.Drawing.Point(400, 38);
            this.btnSelectCert.Name = "btnSelectCert";
            this.btnSelectCert.Size = new System.Drawing.Size(100, 32);
            this.btnSelectCert.TabIndex = 1;
            this.btnSelectCert.Text = "Выбрать...";
            this.btnSelectCert.Click += new System.EventHandler(this.btnSelectCert_Click);

            // URL API
            this.lblUrl.AutoSize = true;
            this.lblUrl.BackColor = UiTheme.Card;
            this.lblUrl.Font = UiTheme.SmallFont;
            this.lblUrl.ForeColor = UiTheme.TextSecondary;
            this.lblUrl.Location = new System.Drawing.Point(20, 86);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Text = "URL API СБИС:";
            this.lblUrl.UseMnemonic = false;

            this.txtUrl.Location = new System.Drawing.Point(20, 106);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(480, 32);
            this.txtUrl.TabIndex = 2;

            // Таймаут
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.BackColor = UiTheme.Card;
            this.lblTimeout.Font = UiTheme.SmallFont;
            this.lblTimeout.ForeColor = UiTheme.TextSecondary;
            this.lblTimeout.Location = new System.Drawing.Point(20, 154);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Text = "Таймаут (сек):";
            this.lblTimeout.UseMnemonic = false;

            this.numTimeout.Location = new System.Drawing.Point(20, 174);
            this.numTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numTimeout.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(130, 32);
            this.numTimeout.TabIndex = 3;
            this.numTimeout.Value = new decimal(new int[] { 5, 0, 0, 0 });

            // Период по умолчанию
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.BackColor = UiTheme.Card;
            this.lblPeriod.Font = UiTheme.SmallFont;
            this.lblPeriod.ForeColor = UiTheme.TextSecondary;
            this.lblPeriod.Location = new System.Drawing.Point(170, 154);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Text = "Период по умолчанию (дней):";
            this.lblPeriod.UseMnemonic = false;

            this.numPeriod.Location = new System.Drawing.Point(170, 174);
            this.numPeriod.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numPeriod.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPeriod.Name = "numPeriod";
            this.numPeriod.Size = new System.Drawing.Size(130, 32);
            this.numPeriod.TabIndex = 4;
            this.numPeriod.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // Адрес доставки
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = UiTheme.Card;
            this.lblAddress.Font = UiTheme.SmallFont;
            this.lblAddress.ForeColor = UiTheme.TextSecondary;
            this.lblAddress.Location = new System.Drawing.Point(20, 222);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Адрес доставки по умолчанию:";
            this.lblAddress.UseMnemonic = false;

            this.txtAddress.Location = new System.Drawing.Point(20, 242);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(480, 32);
            this.txtAddress.TabIndex = 5;

            this.chkRemember.BackColor = UiTheme.Card;
            this.chkRemember.ForeColor = UiTheme.Text;
            this.chkRemember.Location = new System.Drawing.Point(20, 296);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.Size = new System.Drawing.Size(260, 24);
            this.chkRemember.TabIndex = 6;
            this.chkRemember.Text = "Запоминать последний фильтр";
            this.chkRemember.UseMnemonic = false;

            this.card.Controls.Add(this.lblCert);
            this.card.Controls.Add(this.txtCertificate);
            this.card.Controls.Add(this.btnSelectCert);
            this.card.Controls.Add(this.lblUrl);
            this.card.Controls.Add(this.txtUrl);
            this.card.Controls.Add(this.lblTimeout);
            this.card.Controls.Add(this.numTimeout);
            this.card.Controls.Add(this.lblPeriod);
            this.card.Controls.Add(this.numPeriod);
            this.card.Controls.Add(this.lblAddress);
            this.card.Controls.Add(this.txtAddress);
            this.card.Controls.Add(this.chkRemember);

            // Кнопки
            this.btnSave.Font = UiTheme.BodyBold;
            this.btnSave.Glyph = UiTheme.GlyphSave;
            this.btnSave.Kind = UiButtonKind.Primary;
            this.btnSave.Location = new System.Drawing.Point(286, 436);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(136, 36);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Kind = UiButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(432, 436);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 36);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Отмена";

            // SettingsForm
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = UiTheme.Window;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 492);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblSubHeader);
            this.Controls.Add(this.card);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = UiTheme.BodyFont;
            this.ForeColor = UiTheme.Text;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки SbisEtrn";
            this.Load += new System.EventHandler(this.SettingsForm_Load);

            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
