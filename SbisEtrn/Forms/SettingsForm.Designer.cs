namespace SbisEtrn.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCert;
        private System.Windows.Forms.TextBox txtCertificate;
        private System.Windows.Forms.Button btnSelectCert;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.NumericUpDown numPeriod;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        // Палитра в стиле СБИС
        private static readonly System.Drawing.Color SbisBackground = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SbisSurface = System.Drawing.Color.White;
        private static readonly System.Drawing.Color SbisPrimary = System.Drawing.Color.FromArgb(43, 121, 233);
        private static readonly System.Drawing.Color SbisPrimaryHover = System.Drawing.Color.FromArgb(30, 105, 214);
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
            this.lblCert = new System.Windows.Forms.Label();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.btnSelectCert = new System.Windows.Forms.Button();
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.numPeriod = new System.Windows.Forms.NumericUpDown();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriod)).BeginInit();
            this.SuspendLayout();

            int y = 22;

            // lblCert
            this.lblCert.AutoSize = true;
            this.lblCert.ForeColor = SbisTextMuted;
            this.lblCert.Location = new System.Drawing.Point(18, y);
            this.lblCert.Text = "Отпечаток сертификата:";
            y += 22;

            // txtCertificate
            this.txtCertificate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCertificate.BackColor = SbisSurface;
            this.txtCertificate.ForeColor = SbisTextPrimary;
            this.txtCertificate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCertificate.Location = new System.Drawing.Point(18, y);
            this.txtCertificate.Size = new System.Drawing.Size(360, 23);

            // btnSelectCert — secondary
            this.btnSelectCert.BackColor = SbisSurface;
            this.btnSelectCert.ForeColor = SbisTextPrimary;
            this.btnSelectCert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectCert.FlatAppearance.BorderSize = 1;
            this.btnSelectCert.FlatAppearance.BorderColor = SbisBorder;
            this.btnSelectCert.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnSelectCert.UseVisualStyleBackColor = false;
            this.btnSelectCert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectCert.Location = new System.Drawing.Point(388, y - 1);
            this.btnSelectCert.Size = new System.Drawing.Size(140, 25);
            this.btnSelectCert.Text = "Выбрать...";
            this.btnSelectCert.Click += new System.EventHandler(this.btnSelectCert_Click);
            y += 40;

            // lblUrl
            this.lblUrl.AutoSize = true;
            this.lblUrl.ForeColor = SbisTextMuted;
            this.lblUrl.Location = new System.Drawing.Point(18, y);
            this.lblUrl.Text = "URL API СБИС:";
            y += 22;

            // txtUrl
            this.txtUrl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUrl.BackColor = SbisSurface;
            this.txtUrl.ForeColor = SbisTextPrimary;
            this.txtUrl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUrl.Location = new System.Drawing.Point(18, y);
            this.txtUrl.Size = new System.Drawing.Size(510, 23);
            y += 40;

            // lblTimeout
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.ForeColor = SbisTextMuted;
            this.lblTimeout.Location = new System.Drawing.Point(18, y + 2);
            this.lblTimeout.Text = "Таймаут (сек):";
            this.numTimeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numTimeout.BackColor = SbisSurface;
            this.numTimeout.ForeColor = SbisTextPrimary;
            this.numTimeout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTimeout.Location = new System.Drawing.Point(150, y);
            this.numTimeout.Size = new System.Drawing.Size(80, 23);
            this.numTimeout.Minimum = 5;
            this.numTimeout.Maximum = 600;
            y += 35;

            // lblPeriod
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.ForeColor = SbisTextMuted;
            this.lblPeriod.Location = new System.Drawing.Point(18, y + 2);
            this.lblPeriod.Text = "Период по умолчанию (дней):";
            this.numPeriod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPeriod.BackColor = SbisSurface;
            this.numPeriod.ForeColor = SbisTextPrimary;
            this.numPeriod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numPeriod.Location = new System.Drawing.Point(220, y);
            this.numPeriod.Size = new System.Drawing.Size(80, 23);
            this.numPeriod.Minimum = 1;
            this.numPeriod.Maximum = 365;
            y += 40;

            // lblAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.ForeColor = SbisTextMuted;
            this.lblAddress.Location = new System.Drawing.Point(18, y);
            this.lblAddress.Text = "Адрес доставки по умолчанию:";
            y += 22;

            // txtAddress
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.BackColor = SbisSurface;
            this.txtAddress.ForeColor = SbisTextPrimary;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddress.Location = new System.Drawing.Point(18, y);
            this.txtAddress.Size = new System.Drawing.Size(510, 23);
            y += 30;

            // chkRemember
            this.chkRemember.AutoSize = true;
            this.chkRemember.ForeColor = SbisTextPrimary;
            this.chkRemember.Location = new System.Drawing.Point(18, y);
            this.chkRemember.Text = "Запоминать последний фильтр";
            y += 40;

            // btnSave — primary
            this.btnSave.BackColor = SbisPrimary;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = SbisPrimaryHover;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Bold);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Location = new System.Drawing.Point(318, y);
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel — secondary
            this.btnCancel.BackColor = SbisSurface;
            this.btnCancel.ForeColor = SbisTextPrimary;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.BorderColor = SbisBorder;
            this.btnCancel.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Location = new System.Drawing.Point(428, y);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // SettingsForm
            this.ClientSize = new System.Drawing.Size(546, y + 52);
            this.Controls.Add(this.lblCert);
            this.Controls.Add(this.txtCertificate);
            this.Controls.Add(this.btnSelectCert);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblTimeout);
            this.Controls.Add(this.numTimeout);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.numPeriod);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.chkRemember);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.BackColor = SbisBackground;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки SbisEtrn";
            this.Load += new System.EventHandler(this.SettingsForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriod)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}