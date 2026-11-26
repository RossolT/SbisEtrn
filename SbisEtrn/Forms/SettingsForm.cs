using System;
using System.Windows.Forms;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            var s = Program.AppServices.SettingsService.Current;

            txtCertificate.Text = s.CertificateThumbprint ?? string.Empty;
            txtUrl.Text = s.SbisApiUrl ?? string.Empty;
            numTimeout.Value = Math.Max(numTimeout.Minimum,
                Math.Min(numTimeout.Maximum, s.TimeoutSeconds));
            numPeriod.Value = Math.Max(numPeriod.Minimum,
                Math.Min(numPeriod.Maximum, s.DefaultPeriodDays));
            txtAddress.Text = s.DefaultDeliveryAddressFilter ?? string.Empty;
            chkRemember.Checked = s.RememberLastFilter;
        }

        private void btnSelectCert_Click(object sender, EventArgs e)
        {
            var certs = CertificateHelper.GetAvailableCertificates();
            if (certs.Count == 0)
            {
                MessageBox.Show("Сертификаты не найдены.",
                    "Сертификаты", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var picker = new CertificatePickerForm(certs,
                txtCertificate.Text))
            {
                if (picker.ShowDialog(this) == DialogResult.OK)
                    txtCertificate.Text = picker.SelectedThumbprint;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var settings = Program.AppServices.SettingsService.Current;

            settings.CertificateThumbprint = txtCertificate.Text.Trim();
            settings.SbisApiUrl = txtUrl.Text.Trim();
            settings.TimeoutSeconds = (int)numTimeout.Value;
            settings.DefaultPeriodDays = (int)numPeriod.Value;
            settings.DefaultDeliveryAddressFilter = txtAddress.Text.Trim();
            settings.RememberLastFilter = chkRemember.Checked;

            try
            {
                await Program.AppServices.SettingsService.SaveAsync();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить настройки: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Простая форма выбора сертификата из списка.
    /// </summary>
    internal class CertificatePickerForm : Form
    {
        private readonly ListBox _list;

        public string SelectedThumbprint { get; private set; }

        public CertificatePickerForm(
            System.Collections.Generic.List<CertificateInfo> certs,
            string currentThumbprint)
        {
            Text = "Выбор сертификата";
            Size = new System.Drawing.Size(600, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _list = new ListBox
            {
                Dock = DockStyle.Fill,
                DisplayMember = nameof(CertificateInfo.DisplayName)
            };
            _list.DataSource = certs;

            var btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Bottom
            };
            btnOk.Click += (s, e) =>
            {
                if (_list.SelectedItem is CertificateInfo info)
                    SelectedThumbprint = info.Thumbprint;
            };

            Controls.Add(_list);
            Controls.Add(btnOk);
        }
    }
}