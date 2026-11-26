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
                ConfigureServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации приложения: " + ex.Message,
                    "SbisEtrn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            WebView2Warmup.WarmupInBackground();

            Application.Run(new MainForm());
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
