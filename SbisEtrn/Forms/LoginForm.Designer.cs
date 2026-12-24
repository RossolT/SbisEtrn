namespace SbisEtrn.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private UiLogo logoTile;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private RoundedPanel card;
        private System.Windows.Forms.Label lblTitle;
        private UiComboBox cmbCertificates;
        private System.Windows.Forms.Label lblThumbprint;
        private UiTextBox txtThumbprint;
        private UiButton btnRefresh;
        private UiButton btnLogin;
        private UiButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.logoTile = new UiLogo();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.card = new RoundedPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbCertificates = new UiComboBox();
            this.lblThumbprint = new System.Windows.Forms.Label();
            this.txtThumbprint = new UiTextBox();
            this.btnRefresh = new UiButton();
            this.btnLogin = new UiButton();
            this.btnCancel = new UiButton();

            this.card.SuspendLayout();
            this.SuspendLayout();

            // Логотип и заголовок
            this.logoTile.Location = new System.Drawing.Point(28, 26);
            this.logoTile.Name = "logoTile";
            this.logoTile.Size = new System.Drawing.Size(44, 44);
            this.logoTile.TabIndex = 0;

            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = UiTheme.Window;
            this.lblHeader.Font = UiTheme.TitleFont;
            this.lblHeader.ForeColor = UiTheme.Text;
            this.lblHeader.Location = new System.Drawing.Point(86, 24);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Вход в SbisEtrn";
            this.lblHeader.UseMnemonic = false;

            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.BackColor = UiTheme.Window;
            this.lblSubHeader.Font = UiTheme.SmallFont;
            this.lblSubHeader.ForeColor = UiTheme.TextMuted;
            this.lblSubHeader.Location = new System.Drawing.Point(87, 52);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Text = "Выберите сертификат для входа в СБИС";
            this.lblSubHeader.UseMnemonic = false;

            // Карточка с полями
            this.card.BorderColor = UiTheme.Border;
            this.card.BorderThickness = 1;
            this.card.CornerRadius = 14;
            this.card.FillColor = UiTheme.Card;
            this.card.Location = new System.Drawing.Point(24, 92);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(512, 194);
            this.card.TabIndex = 1;

            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = UiTheme.Card;
            this.lblTitle.Font = UiTheme.CaptionFont;
            this.lblTitle.ForeColor = UiTheme.TextMuted;
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "СЕРТИФИКАТ";
            this.lblTitle.UseMnemonic = false;

            this.cmbCertificates.Location = new System.Drawing.Point(20, 38);
            this.cmbCertificates.Name = "cmbCertificates";
            this.cmbCertificates.Size = new System.Drawing.Size(472, 30);
            this.cmbCertificates.TabIndex = 0;
            this.cmbCertificates.SelectedIndexChanged +=
                new System.EventHandler(this.cmbCertificates_SelectedIndexChanged);

            this.lblThumbprint.AutoSize = true;
            this.lblThumbprint.BackColor = UiTheme.Card;
            this.lblThumbprint.Font = UiTheme.SmallFont;
            this.lblThumbprint.ForeColor = UiTheme.TextSecondary;
            this.lblThumbprint.Location = new System.Drawing.Point(20, 82);
            this.lblThumbprint.Name = "lblThumbprint";
            this.lblThumbprint.Text = "Отпечаток:";
            this.lblThumbprint.UseMnemonic = false;

            this.txtThumbprint.Location = new System.Drawing.Point(20, 102);
            this.txtThumbprint.Name = "txtThumbprint";
            this.txtThumbprint.ReadOnly = true;
            this.txtThumbprint.Size = new System.Drawing.Size(472, 32);
            this.txtThumbprint.TabIndex = 1;

            this.btnRefresh.AlignLeft = false;
            this.btnRefresh.Glyph = UiTheme.GlyphRefresh;
            this.btnRefresh.Kind = UiButtonKind.Secondary;
            this.btnRefresh.Location = new System.Drawing.Point(20, 146);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(176, 34);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить список";
            this.btnRefresh.Click +=
                new System.EventHandler(this.btnRefresh_Click);

            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.cmbCertificates);
            this.card.Controls.Add(this.lblThumbprint);
            this.card.Controls.Add(this.txtThumbprint);
            this.card.Controls.Add(this.btnRefresh);

            // Кнопки внизу
            this.btnLogin.Font = UiTheme.BodyBold;
            this.btnLogin.Glyph = UiTheme.GlyphAccept;
            this.btnLogin.Kind = UiButtonKind.Primary;
            this.btnLogin.Location = new System.Drawing.Point(282, 310);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(130, 36);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Войти";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Kind = UiButtonKind.Secondary;
            this.btnCancel.Location = new System.Drawing.Point(424, 310);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 36);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Отмена";

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = UiTheme.Window;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 370);
            this.Controls.Add(this.logoTile);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblSubHeader);
            this.Controls.Add(this.card);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCancel);
            this.Font = UiTheme.BodyFont;
            this.ForeColor = UiTheme.Text;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SbisEtrn " + UiTheme.AppVersion + " — вход";
            this.card.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
