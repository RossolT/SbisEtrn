namespace SbisEtrn.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbCertificates;
        private System.Windows.Forms.Label lblThumbprint;
        private System.Windows.Forms.TextBox txtThumbprint;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogin;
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbCertificates = new System.Windows.Forms.ComboBox();
            this.lblThumbprint = new System.Windows.Forms.Label();
            this.txtThumbprint = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = SbisTextPrimary;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 21);
            this.lblTitle.Text = "Выбор сертификата для входа в СБИС";
            //
            // cmbCertificates
            //
            this.cmbCertificates.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCertificates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCertificates.BackColor = SbisSurface;
            this.cmbCertificates.ForeColor = SbisTextPrimary;
            this.cmbCertificates.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbCertificates.Location = new System.Drawing.Point(20, 60);
            this.cmbCertificates.Name = "cmbCertificates";
            this.cmbCertificates.Size = new System.Drawing.Size(480, 25);
            this.cmbCertificates.SelectedIndexChanged +=
                new System.EventHandler(this.cmbCertificates_SelectedIndexChanged);
            //
            // lblThumbprint
            //
            this.lblThumbprint.AutoSize = true;
            this.lblThumbprint.ForeColor = SbisTextMuted;
            this.lblThumbprint.Location = new System.Drawing.Point(20, 100);
            this.lblThumbprint.Name = "lblThumbprint";
            this.lblThumbprint.Size = new System.Drawing.Size(80, 15);
            this.lblThumbprint.Text = "Отпечаток:";
            //
            // txtThumbprint
            //
            this.txtThumbprint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtThumbprint.BackColor = SbisSurface;
            this.txtThumbprint.ForeColor = SbisTextPrimary;
            this.txtThumbprint.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtThumbprint.Location = new System.Drawing.Point(20, 120);
            this.txtThumbprint.Name = "txtThumbprint";
            this.txtThumbprint.ReadOnly = true;
            this.txtThumbprint.Size = new System.Drawing.Size(480, 25);
            //
            // btnRefresh — secondary
            //
            this.btnRefresh.BackColor = SbisSurface;
            this.btnRefresh.ForeColor = SbisTextPrimary;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatAppearance.BorderColor = SbisBorder;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Location = new System.Drawing.Point(20, 160);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 32);
            this.btnRefresh.Text = "Обновить список";
            this.btnRefresh.Click +=
                new System.EventHandler(this.btnRefresh_Click);
            //
            // btnLogin — primary
            //
            this.btnLogin.BackColor = SbisPrimary;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = SbisPrimaryHover;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Location = new System.Drawing.Point(280, 210);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(105, 32);
            this.btnLogin.Text = "Войти";
            this.btnLogin.Click +=
                new System.EventHandler(this.btnLogin_Click);
            //
            // btnCancel — secondary
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.BackColor = SbisSurface;
            this.btnCancel.ForeColor = SbisTextPrimary;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.BorderColor = SbisBorder;
            this.btnCancel.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Location = new System.Drawing.Point(395, 210);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(105, 32);
            this.btnCancel.Text = "Отмена";
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 260);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cmbCertificates);
            this.Controls.Add(this.lblThumbprint);
            this.Controls.Add(this.txtThumbprint);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCancel);
            this.BackColor = SbisBackground;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход в SbisEtrn";
            this.ResumeLayout(false);
        }
    }
}