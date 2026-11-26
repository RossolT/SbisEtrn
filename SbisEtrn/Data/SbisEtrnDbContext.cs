using System;
using System.Data.SQLite;
using System.IO;

namespace SbisEtrn.Data
{
    /// <summary>
    /// Контекст подключения к SQLite. Управляет соединением и предоставляет
    /// методы для создания команды и открытия/закрытия соединения.
    /// </summary>
    public class SbisEtrnDbContext : IDisposable
    {
        private readonly string _connectionString;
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
                SyncMode = SynchronizationModes.Normal
            }.ToString();
        }

        /// <summary>
        /// Открывает соединение (если ещё не открыто).
        /// </summary>
        public SQLiteConnection GetConnection()
        {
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
        /// Создаёт SQLite-команду с указанным SQL.
        /// </summary>
        public SQLiteCommand CreateCommand(string sql, SQLiteConnection connection = null)
        {
            var conn = connection ?? GetConnection();
            return new SQLiteCommand(sql, conn);
        }

        public void Dispose()
        {
            if (_disposed) return;

            if (_connection != null)
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                    _connection.Close();

                _connection.Dispose();
                _connection = null;
            }

            _disposed = true;
        }
    }
}