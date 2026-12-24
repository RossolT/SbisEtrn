using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using SbisEtrn.Helpers;

namespace SbisEtrn.Forms
{
    /// <summary>
    /// Открывает URL в встроенном браузере (Edge WebView2).
    /// Пока страница грузится, показывает панель «Загрузка документа…».
    /// </summary>
    public partial class DocumentViewerForm : Form
    {
        private readonly string _url;

        private string _pendingUrl;
        private readonly string _title;
        private readonly System.Drawing.Icon _appIcon;
        private bool _initialized;

        public DocumentViewerForm(string url, string title)
        {
            _url = url;
            _title = title ?? "Просмотр документа";
            InitializeComponent();
            UiTheme.EnableDarkTitleBar(this);
            _appIcon = System.Drawing.Icon.ExtractAssociatedIcon(
                Application.ExecutablePath);
            if (_appIcon != null)
                Icon = _appIcon;
        }

        private async void DocumentViewerForm_Load(object sender, EventArgs e)
        {
            Text = _title;

            // Панель загрузки видна сразу, WebView2 пока скрыт.
            _loadingPanel.Visible = true;
            _loadingPanel.BringToFront();
            _webView.Visible = false;

            try
            {
                // Профиль в AppData\SbisEtrn\WebView2 — там будут храниться cookie Saby.
                string userDataFolder = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "SbisEtrn", "WebView2");

                // Environment уже прогревается при старте приложения — берём общий.
                var env = await WebView2Warmup.GetEnvironmentAsync();
                await _webView.EnsureCoreWebView2Async(env);

                // Подписываемся на события навигации.
                _webView.CoreWebView2.NavigationStarting += (s, args) =>
                {
                    _lblLoading.Text = "Загрузка документа…";
                    _loadingPanel.Visible = true;
                    _loadingPanel.BringToFront();
                };

                _webView.CoreWebView2.NavigationCompleted += (s, args) =>
                {
                    _webView.Visible = true;
                    _loadingPanel.Visible = false;

                    if (!args.IsSuccess)
                    {
                        Logger.Warn($"Навигация завершилась с ошибкой: " +
                                    $"WebErrorStatus={args.WebErrorStatus}");
                        _lblLoading.Text = "Ошибка загрузки: " + args.WebErrorStatus;
                        _loadingPanel.Visible = true;
                        _loadingPanel.BringToFront();
                    }
                    else
                    {
                        Logger.Info("WebView2: страница загружена.");
                    }
                };

                // Также ловим дом-контент — иногда NavigationCompleted
                // приходит до полной отрисовки.
                _webView.CoreWebView2.DOMContentLoaded += (s, args) =>
                {
                    _webView.Visible = true;
                    _loadingPanel.Visible = false;
                };

                _initialized = true;
                //_webView.CoreWebView2.Navigate(_url);

                string targetUrl = !string.IsNullOrWhiteSpace(_pendingUrl) ? _pendingUrl : _url;
                _webView.CoreWebView2.Navigate(targetUrl);

                Logger.Info($"WebView2 открыт: {_url}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка WebView2", ex);

                _lblLoading.Text = "Не удалось открыть встроенный браузер.";
                _loadingPanel.Visible = true;
                _loadingPanel.BringToFront();

                var result = UiMessageBox.Show(this,
                    "Не удалось открыть встроенный браузер WebView2.\n\n" +
                    "Вероятно, не установлен WebView2 Runtime.\n\n" +
                    "Открыть ссылку во внешнем браузере?\n\n" +
                    "Детали: " + ex.Message,
                    "WebView2", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = _url,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex2)
                    {
                        UiMessageBox.Show(this, "Не удалось открыть ссылку: " + ex2.Message,
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                Close();
            }
        }
        /// <summary>
        /// Перейти на новый URL, не пересоздавая форму и WebView2.
        /// Используется, когда форма уже открыта и переиспользуется.
        /// </summary>
        public void NavigateTo(string url, string title)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            Text = title ?? "Просмотр документа";

            _loadingPanel.Visible = true;
            _loadingPanel.BringToFront();
            _webView.Visible = false;

            if (_initialized && _webView.CoreWebView2 != null)
            {
                _webView.CoreWebView2.Navigate(url);
                Logger.Info($"WebView2 переходит на: {url}");
            }
            else
            {
                // Форма ещё не успела инициализироваться — сохраним URL
                // и откроем его после Load.
                _pendingUrl = url;
            }
        }
    }
}