using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Forms
{
    public partial class LoginForm : Form
    {
        private List<CertificateInfo> _certificates;

        public LoginForm()
        {
            InitializeComponent();
            UiTheme.EnableDarkTitleBar(this);
            UiTheme.ApplyAppIcon(this);
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Logger.Info("========== LoginForm загружена ==========");

            LoadCertificates();

            // Подставляем сохранённый ранее отпечаток.
            var saved = Program.AppServices.SettingsService.Current.CertificateThumbprint;
            if (!string.IsNullOrWhiteSpace(saved))
            {
                Logger.Info($"Ищем сохранённый сертификат: {saved}");

                var match = _certificates.FirstOrDefault(c =>
                    c.Thumbprint.Equals(saved, StringComparison.OrdinalIgnoreCase));

                if (match != null)
                {
                    cmbCertificates.SelectedItem = match;
                    Logger.Info($"Сертификат найден и выбран: {match.DisplayName}");
                }
                else
                {
                    Logger.Warn("Сохранённый сертификат не найден среди доступных.");
                }
            }
        }

        private void LoadCertificates()
        {
            try
            {
                Logger.Info("Загрузка списка сертификатов из хранилища...");

                _certificates = CertificateHelper.GetAvailableCertificates();

                Logger.Info($"Найдено сертификатов: {_certificates.Count}");

                cmbCertificates.DataSource = null;
                cmbCertificates.DisplayMember = nameof(CertificateInfo.DisplayName);
                cmbCertificates.ValueMember = nameof(CertificateInfo.Thumbprint);
                cmbCertificates.DataSource = _certificates;

                if (_certificates.Count == 0)
                {
                    Logger.Warn("Сертификаты не найдены.");

                    UiMessageBox.Show(this,
                        "Не найдено ни одного сертификата с закрытым ключом.\n" +
                        "Убедитесь, что установлен КриптоПро CSP и вставлен носитель.",
                        "Сертификаты", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    foreach (var c in _certificates)
                        Logger.Info($"  · {c.DisplayName} [{c.Thumbprint}] действ. до {c.NotAfter:dd.MM.yyyy}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка чтения сертификатов", ex);

                UiMessageBox.Show(this,
                    $"Ошибка чтения сертификатов: {ex.Message}\n\n" +
                    $"Подробности: {Logger.CurrentLogPath}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCertificates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCertificates.SelectedItem is CertificateInfo info)
                txtThumbprint.Text = info.Thumbprint;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Logger.Info("--- Обновление списка сертификатов ---");
            LoadCertificates();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!(cmbCertificates.SelectedItem is CertificateInfo cert))
            {
                UiMessageBox.Show(this, "Выберите сертификат.",
                    "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!cert.IsValid)
            {
                Logger.Warn($"Сертификат недействителен: {cert.DisplayName}");

                UiMessageBox.Show(this, "Срок действия сертификата истёк или он ещё не вступил в силу.",
                    "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Logger.Info($"--- Попытка входа с сертификатом: {cert.DisplayName} ---");
            Logger.Info($"Отпечаток: {cert.Thumbprint}");

            btnLogin.Enabled = false;
            try
            {
                var auth = Program.AppServices.AuthService;
                var response = await auth.AuthenticateAsync(cert.Thumbprint);

                Logger.Info($"Аутентификация прошла успешно. SessionId = {response.SessionId}");

                // Сохраняем отпечаток в настройках.
                await Program.AppServices.SettingsService
                    .UpdateCertificateThumbprintAsync(cert.Thumbprint);

                Logger.Info("Отпечаток сертификата сохранён в настройках.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка аутентификации", ex);

                UiMessageBox.Show(this,
                    $"Не удалось войти: {ex.Message}\n\n" +
                    $"Подробности смотрите в логе:\n{Logger.CurrentLogPath}",
                    "Ошибка аутентификации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}