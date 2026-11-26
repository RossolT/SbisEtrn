using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace SbisEtrn.Helpers
{
    /// <summary>
    /// Общий CoreWebView2Environment на всё приложение.
    /// Создаётся один раз, прогревается в фоне при старте.
    /// </summary>
    public static class WebView2Warmup
    {
        private static readonly object Sync = new object();
        private static Task<CoreWebView2Environment> _task;

        public static string UserDataFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SbisEtrn", "WebView2");

        /// <summary>
        /// Возвращает общий Environment; при первом вызове — создаёт.
        /// Безопасно вызывать из любого потока и многократно.
        /// </summary>
        public static Task<CoreWebView2Environment> GetEnvironmentAsync()
        {
            lock (Sync)
            {
                if (_task == null || _task.IsFaulted || _task.IsCanceled)
                {
                    var options = new CoreWebView2EnvironmentOptions(
                        additionalBrowserArguments:
                            "--disable-background-timer-throttling " +
                            "--disable-renderer-backgrounding " +
                            "--disable-backgrounding-occluded-windows");

                    _task = CoreWebView2Environment.CreateAsync(
                        browserExecutableFolder: null,
                        userDataFolder: UserDataFolder,
                        options: options);
                }
                return _task;
            }
        }

        /// <summary>
        /// Вызвать один раз при старте приложения.
        /// Прогрев идёт в фоне, приложение не блокируется.
        /// </summary>
        public static void WarmupInBackground()
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await GetEnvironmentAsync().ConfigureAwait(false);
                    Logger.Info("WebView2 environment прогрет.");
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Не удалось прогреть WebView2: {ex.Message}");
                }
            });
        }
    }
}