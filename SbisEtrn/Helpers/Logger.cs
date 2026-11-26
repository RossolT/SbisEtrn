using System;
using System.IO;
using System.Linq;
using System.Text;

namespace SbisEtrn.Helpers
{
    /// <summary>
    /// Статический файловый логгер с ротацией.
    /// Держит не более 3 файлов по 2 МБ (итого ~6 МБ на диске).
    /// Публичное API сохранено полностью.
    /// </summary>
    public static class Logger
    {
        private const long MaxBytes = 2 * 1024 * 1024; // 2 МБ на файл
        private const int KeepFiles = 3;               // максимум 3 файла
        private const string DirName = "Logs";
        private const string BaseName = "sbis";

        private static readonly object Sync = new object();
        private static StreamWriter _writer;
        private static int _writeCount;

        private static string LogDir => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DirName);
        private static string CurrentFile => Path.Combine(LogDir, BaseName + ".log");

        /// <summary>Путь к текущему активному лог-файлу.</summary>
        public static string CurrentLogPath => CurrentFile;

        // ============================================================
        //  Публичное API
        // ============================================================

        public static void Info(string message) => Write("INFO", message);
        public static void Warn(string message) => Write("WARN", message);
        public static void Error(string message) => Write("ERROR", message);
        public static void Debug(string message) => Write("DEBUG", message);

        /// <summary>
        /// Универсальная перегрузка для HTTP-логов.
        /// Принимает любое число аргументов любого типа, склеивает через " | ".
        /// Пример:
        ///     Logger.Http("ЗАПРОС", "СБИС.СписокИзменений", url, body, null, 200);
        /// </summary>
        public static void Http(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                Write("HTTP", string.Empty);
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < args.Length; i++)
            {
                if (i > 0) sb.Append(" | ");
                sb.Append(args[i]?.ToString() ?? string.Empty);
            }
            Write("HTTP", sb.ToString());
        }

        public static void Error(string message, Exception ex) =>
            Write("ERROR", message + Environment.NewLine + ex);

        // ============================================================
        //  Внутреннее
        // ============================================================

        private static void Write(string level, string message)
        {
            if (message == null) message = string.Empty;

            lock (Sync)
            {
                try
                {
                    if (_writer == null)
                        OpenWriter();

                    // Проверяем размер ДО записи, чтобы файл не «перескочил» лимит на порядок.
                    if (_writer.BaseStream.Length >= MaxBytes)
                        Rollover();

                    _writer.WriteLine(
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level,-5}] {message}");

                    // Периодически подчищаем — раз в 64 записи.
                    _writeCount++;
                    if ((_writeCount & 0x3F) == 0)
                        Cleanup();
                }
                catch (Exception ex)
                {
                    // Полная квалификация, иначе конфликт с нашим методом Debug(string).
                    System.Diagnostics.Debug.WriteLine(
                        $"[Logger] Ошибка записи: {ex.Message}");
                }
            }
        }

        private static void OpenWriter()
        {
            Directory.CreateDirectory(LogDir);

            var fs = new FileStream(
                CurrentFile,
                FileMode.Append,
                FileAccess.Write,
                FileShare.ReadWrite);   // лог можно открыть в редакторе, пока приложение пишет

            _writer = new StreamWriter(fs, new UTF8Encoding(false))
            {
                AutoFlush = true
            };
        }

        private static void Rollover()
        {
            try
            {
                _writer?.Flush();
                _writer?.Dispose();
                _writer = null;

                if (File.Exists(CurrentFile))
                {
                    string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    string archived = Path.Combine(LogDir, $"{BaseName}-{stamp}.log");

                    // На случай коллизии имён в одну секунду.
                    int i = 1;
                    while (File.Exists(archived))
                        archived = Path.Combine(LogDir, $"{BaseName}-{stamp}-{i++}.log");

                    File.Move(CurrentFile, archived);
                }

                OpenWriter();
                Cleanup();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Logger] Ошибка ротации: {ex.Message}");
                try { OpenWriter(); } catch { /* ignore */ }
            }
        }

        /// <summary>
        /// Оставляет только KeepFiles самых свежих файлов (по LastWriteTimeUtc),
        /// остальные удаляет. Итого на диске не более 3 файлов.
        /// </summary>
        private static void Cleanup()
        {
            try
            {
                var files = new DirectoryInfo(LogDir)
                    .GetFiles(BaseName + "*.log")
                    .OrderByDescending(f => f.LastWriteTimeUtc)
                    .ToList();

                for (int i = KeepFiles; i < files.Count; i++)
                {
                    try { files[i].Delete(); }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"[Logger] Не удалить {files[i].FullName}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Logger] Ошибка очистки: {ex.Message}");
            }
        }

        /// <summary>
        /// Опционально — вызвать в FormClosing, чтобы корректно закрыть поток.
        /// Если не вызывать, файл всё равно закроется при завершении процесса.
        /// </summary>
        public static void Shutdown()
        {
            lock (Sync)
            {
                try
                {
                    _writer?.Flush();
                    _writer?.Dispose();
                }
                catch { /* ignore */ }
                finally { _writer = null; }
            }
        }
    }
}