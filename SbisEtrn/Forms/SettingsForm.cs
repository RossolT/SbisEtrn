using System;
using System.Drawing;
using System.Windows.Forms;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            UiTheme.EnableDarkTitleBar(this);
            UiTheme.ApplyAppIcon(this);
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
                UiMessageBox.Show(this, "Сертификаты не найдены.",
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
                UiMessageBox.Show(this,
                    "Не удалось сохранить настройки: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Простая тёмная форма выбора сертификата из списка.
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
            ClientSize = new Size(620, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiTheme.Window;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            AutoScaleMode = AutoScaleMode.None;
            UiTheme.EnableDarkTitleBar(this);
            UiTheme.ApplyAppIcon(this);

            var card = new RoundedPanel
            {
                Location = new Point(16, 14),
                Size = new Size(588, 348),
                FillColor = UiTheme.Card,
                BorderColor = UiTheme.Border,
                BorderThickness = 1,
                CornerRadius = 14
            };
            Controls.Add(card);

            _list = new ListBox
            {
                Location = new Point(12, 12),
                Size = new Size(564, 324),
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.Text,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30,
                IntegralHeight = false,
                Font = UiTheme.BodyFont,
                DisplayMember = nameof(CertificateInfo.DisplayName),
                TabIndex = 0
            };
            _list.DrawItem += ListOnDrawItem;
            card.Controls.Add(_list);
            _list.DataSource = certs;

            if (!string.IsNullOrWhiteSpace(currentThumbprint))
            {
                for (int i = 0; i < certs.Count; i++)
                {
                    if (string.Equals(certs[i].Thumbprint, currentThumbprint,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        _list.SelectedIndex = i;
                        break;
                    }
                }
            }
            if (_list.SelectedIndex < 0 && certs.Count > 0)
                _list.SelectedIndex = 0;

            var btnOk = new UiButton
            {
                Text = "Выбрать",
                Kind = UiButtonKind.Primary,
                Glyph = UiTheme.GlyphAccept,
                Font = UiTheme.BodyBold,
                Size = new Size(130, 36),
                Location = new Point(620 - 16 - 130, 382),
                TabIndex = 1
            };
            btnOk.Click += (s, e) =>
            {
                if (_list.SelectedItem is CertificateInfo info)
                {
                    SelectedThumbprint = info.Thumbprint;
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    UiMessageBox.Show(this, "Выберите сертификат.",
                        "Выбор сертификата", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            var btnCancel = new UiButton
            {
                Text = "Отмена",
                Kind = UiButtonKind.Secondary,
                DialogResult = DialogResult.Cancel,
                Size = new Size(108, 36),
                Location = new Point(620 - 16 - 130 - 10 - 108, 382),
                TabIndex = 2
            };

            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void ListOnDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _list.Items.Count) return;

            var g = e.Graphics;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var bounds = e.Bounds;

            using (var brush = new SolidBrush(selected ? UiTheme.PrimarySoft : UiTheme.Input))
                g.FillRectangle(brush, bounds);

            if (selected)
            {
                using (var pen = new Pen(UiTheme.Primary, 1f))
                    g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            var item = _list.Items[e.Index];
            string text = _list.GetItemText(item);
            var textRect = new Rectangle(bounds.X + 10, bounds.Y,
                Math.Max(0, bounds.Width - 14), bounds.Height);
            TextRenderer.DrawText(g, text, _list.Font, textRect,
                selected ? UiTheme.Text : UiTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine);
        }
    }
}
