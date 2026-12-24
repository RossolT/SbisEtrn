using SbisEtrn.Api;
using SbisEtrn.Data;
using SbisEtrn.Data.Repositories;
using SbisEtrn.Forms;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using SbisEtrn.Services;
using System;
using System.IO;
using System.Windows.Forms;

namespace SbisEtrn
{
    internal static class Program
    {
        /// <summary>
        /// Простой сервис-локатор. Хранит все зависимости приложения.
        /// </summary>
        public static class AppServices
        {
            public static SbisEtrnDbContext DbContext { get; internal set; }
            public static IDocumentRepository DocumentRepository { get; internal set; }
            public static ISettingsRepository SettingsRepository { get; internal set; }
            public static AppSettingsService SettingsService { get; internal set; }
            public static ISbisApiClient ApiClient { get; internal set; }
            public static AuthService AuthService { get; internal set; }
            public static CryptoService CryptoService { get; internal set; }
            public static DocumentService DocumentService { get; internal set; }
            public static SyncService SyncService { get; internal set; }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                try
                {
                    ConfigureServices();
                }
                catch (Exception ex)
                {
                    Logger.Error("Ошибка инициализации приложения", ex);
                    UiMessageBox.Show("Ошибка инициализации приложения: " + ex.Message,
                        "SbisEtrn " + UiTheme.AppVersion, MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                WebView2Warmup.WarmupInBackground();

                using (var mainForm = new MainForm())
                    Application.Run(mainForm);
            }
            finally
            {
                CleanupServices();
            }
        }

        /// <summary>
        /// Завершает сессию СБИС и освобождает ресурсы приложения при выходе.
        /// </summary>
        private static void CleanupServices()
        {
            try
            {
                var auth = AppServices.AuthService;
                if (auth != null && auth.IsAuthenticated)
                {
                    try
                    {
                        var logoutTask = auth.LogoutAsync();
                        if (!logoutTask.Wait(TimeSpan.FromSeconds(5)))
                            Logger.Warn("Завершение сессии СБИС не уложилось в 5 секунд.");
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Ошибка завершения сессии СБИС: {ex.Message}");
                    }
                }
            }
            finally
            {
                try
                {
                    (AppServices.ApiClient as IDisposable)?.Dispose();
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Ошибка освобождения API-клиента: {ex.Message}");
                }

                try
                {
                    AppServices.DbContext?.Dispose();
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Ошибка закрытия базы данных: {ex.Message}");
                }

                AppServices.ApiClient = null;
                AppServices.DbContext = null;

                Logger.Info("========== Приложение завершено ==========");
                Logger.Shutdown();
            }
        }

        private static void ConfigureServices()
        {
            // 1. База данных.
            //string dbPath = Path.Combine(
            //    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            //    "SbisEtrn", "sbis_etrn.db");
            string dbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "sbis_etrn.db");

            AppServices.DbContext = new SbisEtrnDbContext(dbPath);
            new DatabaseInitializer(AppServices.DbContext).EnsureCreated();

            // 2. Репозитории.
            AppServices.DocumentRepository = new DocumentRepository(AppServices.DbContext);
            AppServices.SettingsRepository = new SettingsRepository(AppServices.DbContext);

            // 3. Сервис настроек.
            AppServices.SettingsService = new AppSettingsService(AppServices.SettingsRepository);
            AppServices.SettingsService.LoadAsync().GetAwaiter().GetResult();

            // 3.1. Тема оформления (тёмная по умолчанию).
            UiTheme.Initialize(!string.Equals(
                AppServices.SettingsService.Current.Theme, "Light",
                StringComparison.OrdinalIgnoreCase));

            // 4. API-клиент.
            var apiSettings = new SbisApiSettings
            {
                BaseUrl = AppServices.SettingsService.Current.SbisApiUrl,
                TimeoutSeconds = AppServices.SettingsService.Current.TimeoutSeconds
            };
            AppServices.ApiClient = SbisApiClientFactory.Create(apiSettings);

            // 5. Сервисы.
            AppServices.AuthService = new AuthService(
                AppServices.ApiClient, AppServices.SettingsService);
            AppServices.CryptoService = new CryptoService();
            AppServices.DocumentService = new DocumentService(
                AppServices.ApiClient,
                AppServices.DocumentRepository,
                AppServices.AuthService,
                AppServices.CryptoService);
            AppServices.SyncService = new SyncService(
                AppServices.ApiClient,
                AppServices.DocumentRepository,
                AppServices.SettingsRepository,
                AppServices.AuthService);
        }
    }
}
