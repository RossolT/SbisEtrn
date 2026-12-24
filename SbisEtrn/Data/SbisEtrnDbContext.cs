using System;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SbisEtrn.Data
{
    /// <summary>
    /// Контекст подключения к SQLite. Управляет соединением и обеспечивает
    /// потокобезопасный (последовательный) доступ к нему из разных задач.
    /// </summary>
    public class SbisEtrnDbContext : IDisposable
    {
        private readonly string _connectionString;
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private SQLiteConnection _connection;
        private bool _disposed;

        /// <summary>
        /// Путь к файлу базы данных.
        /// </summary>
        public string DatabasePath { get; }

        public SbisEtrnDbContext(string databasePath)
        {
            if (string.IsNullOrWhiteSpace(databasePath))
                throw new ArgumentException("Не указан путь к базе данных.",
                    nameof(databasePath));

            DatabasePath = databasePath;

            // Создаём директорию, если её нет.
            var dir = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            _connectionString = new SQLiteConnectionStringBuilder
            {
                DataSource = databasePath,
                Version = 3,
                ForeignKeys = true,
                JournalMode = SQLiteJournalModeEnum.Wal,
                SyncMode = SynchronizationModes.Normal,
                BusyTimeout = 5000
            }.ToString();
        }

        /// <summary>
        /// Открывает соединение (если ещё не открыто). Вызывать только под <see cref="_gate"/>.
        /// </summary>
        private SQLiteConnection GetConnectionLocked()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(SbisEtrnDbContext));

            if (_connection == null)
            {
                _connection = new SQLiteConnection(_connectionString);
            }

            if (_connection.State != System.Data.ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }

        /// <summary>
        /// Потокобезопасно выполняет операцию с БД и возвращает результат.
        /// Все операции сериализуются через семафор, т.к. соединение SQLite
        /// не допускает одновременного использования из нескольких потоков.
        /// </summary>
        public async Task<T> ExecuteAsync<T>(Func<SQLiteConnection, T> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            if (_disposed) throw new ObjectDisposedException(nameof(SbisEtrnDbContext));

            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                return await Task.Run(() => action(GetConnectionLocked()))
                    .ConfigureAwait(false);
            }
            finally
            {
                _gate.Release();
            }
        }

        /// <summary>
        /// Потокобезопасно выполняет операцию с БД без возврата результата.
        /// </summary>
        public Task ExecuteAsync(Action<SQLiteConnection> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            return ExecuteAsync<object>(conn =>
            {
                action(conn);
                return null;
            });
        }

        /// <summary>
        /// Синхронный потокобезопасный вариант (для инициализации БД при старте).
        /// </summary>
        public T Execute<T>(Func<SQLiteConnection, T> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            if (_disposed) throw new ObjectDisposedException(nameof(SbisEtrnDbContext));

            _gate.Wait();
            try
            {
                return action(GetConnectionLocked());
            }
            finally
            {
                _gate.Release();
            }
        }

        /// <summary>
        /// Синхронный потокобезопасный вариант без возврата результата.
        /// </summary>
        public void Execute(Action<SQLiteConnection> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            Execute<object>(conn =>
            {
                action(conn);
                return null;
            });
        }

        public void Dispose()
        {
            if (_disposed) return;

            // Дожидаемся завершения текущей операции с БД, чтобы не закрыть
            // соединение во время выполнения запроса.
            _gate.Wait();
            try
            {
                if (_disposed) return;
                _disposed = true;

                if (_connection != null)
                {
                    if (_connection.State == System.Data.ConnectionState.Open)
                        _connection.Close();

                    _connection.Dispose();
                    _connection = null;
                }
            }
            finally
            {
                _gate.Release();
                _gate.Dispose();
            }
        }
    }
}
