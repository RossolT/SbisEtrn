using System;
using System.Data.SQLite;

namespace SbisEtrn.Data
{
    public class DatabaseInitializer
    {
        private readonly SbisEtrnDbContext _context;

        public DatabaseInitializer(SbisEtrnDbContext context)
        {
            _context = context;
        }

        public void EnsureCreated()
        {
            _context.Execute(conn =>
            {
                CreateTables(conn);
                MigrateColumns(conn);
                CreateIndexes(conn);
                BackfillOrganizationKeys(conn);
            });
        }

        // ================================================================
        // Шаг 1 — таблицы
        // ================================================================

        private static void CreateTables(SQLiteConnection conn)
        {
            Exec(conn, @"
CREATE TABLE IF NOT EXISTS Documents (
    Id              TEXT PRIMARY KEY NOT NULL,
    Number          TEXT NULL,
    DocumentDate    TEXT NULL,
    Status          TEXT NULL,
    StateCode       INTEGER NULL,
    Contractor      TEXT NULL,
    ContractorInn   TEXT NULL,
    DeliveryAddress TEXT NULL,
    Direction       TEXT NULL,
    LastSyncUtc     TEXT NULL
);");

            Exec(conn, @"
CREATE TABLE IF NOT EXISTS XmlCache (
    DocumentId    TEXT PRIMARY KEY NOT NULL,
    FileName      TEXT NULL,
    SourceLink    TEXT NULL,
    XmlGzip       BLOB NOT NULL,
    DownloadedUtc TEXT NOT NULL
);");

            Exec(conn, @"
CREATE TABLE IF NOT EXISTS Settings (
    Key         TEXT PRIMARY KEY NOT NULL,
    Value       TEXT NULL,
    UpdatedUtc  TEXT NULL
);");

            Exec(conn, @"
CREATE TABLE IF NOT EXISTS SyncState (
    Key         TEXT PRIMARY KEY NOT NULL,
    Value       TEXT NULL,
    UpdatedUtc  TEXT NULL
);");
        }

        // ================================================================
        // Шаг 2 — миграции колонок
        // ================================================================

        private static void MigrateColumns(SQLiteConnection conn)
        {
            TryAddColumn(conn, "Documents", "LoadingAddress", "TEXT NULL");
            TryAddColumn(conn, "Documents", "ShipperName", "TEXT NULL");
            TryAddColumn(conn, "Documents", "ShipperInn", "TEXT NULL");
            TryAddColumn(conn, "Documents", "CarrierName", "TEXT NULL");
            TryAddColumn(conn, "Documents", "CarrierInn", "TEXT NULL");
            TryAddColumn(conn, "Documents", "Kind", "TEXT NULL");
            TryAddColumn(conn, "Documents", "XmlCachedUtc", "TEXT NULL");
            TryAddColumn(conn, "Documents", "TransportCode", "TEXT NULL");
            TryAddColumn(conn, "Documents", "TransportPhase", "TEXT NULL");
            TryAddColumn(conn, "Documents", "TransportTransition", "TEXT NULL");
            TryAddColumn(conn, "Documents", "StateCode", "INTEGER NULL");
            TryAddColumn(conn, "Documents", "PackageCount", "INTEGER NULL");
            TryAddColumn(conn, "Documents", "GrossWeight", "REAL NULL");
            TryAddColumn(conn, "Documents", "CargoName", "TEXT NULL");
            TryAddColumn(conn, "Documents", "OurOrganizationFullName", "TEXT NULL");
            TryAddColumn(conn, "Documents", "PdfLink", "TEXT NULL");
            TryAddColumn(conn, "Documents", "DocumentUrl", "TEXT NULL");
            TryAddColumn(conn, "Documents", "OurOrganizationKey", "TEXT NULL");
        }

        private static void TryAddColumn(SQLiteConnection conn,
            string table, string column, string type)
        {
            try
            {
                if (ColumnExists(conn, table, column)) return;

                using (var cmd = new SQLiteCommand(
                    $"ALTER TABLE {table} ADD COLUMN {column} {type};", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"TryAddColumn({table}.{column}) failed: {ex.Message}");
            }
        }

        private static bool ColumnExists(SQLiteConnection conn, string table, string column)
        {
            try
            {
                using (var cmd = new SQLiteCommand($"PRAGMA table_info({table});", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var name = reader["name"] as string;
                        if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
            }
            catch { }

            return false;
        }

        // ================================================================
        // Шаг 3 — индексы
        // ================================================================

        private static void CreateIndexes(SQLiteConnection conn)
        {
            TryCreateIndex(conn, "IX_Documents_DocumentDate",
                "CREATE INDEX IF NOT EXISTS IX_Documents_DocumentDate " +
                "ON Documents (DocumentDate);");

            TryCreateIndex(conn, "IX_Documents_DeliveryAddress",
                "CREATE INDEX IF NOT EXISTS IX_Documents_DeliveryAddress " +
                "ON Documents (DeliveryAddress);");

            TryCreateIndex(conn, "IX_Documents_StateCode",
                "CREATE INDEX IF NOT EXISTS IX_Documents_StateCode " +
                "ON Documents (StateCode);");

            TryCreateIndex(conn, "IX_Documents_OurOrganizationKey",
                "CREATE INDEX IF NOT EXISTS IX_Documents_OurOrganizationKey " +
                "ON Documents (OurOrganizationKey);");
        }

        /// <summary>
        /// Заполняет ключ организации для старых записей, сохранённых до появления
        /// колонки OurOrganizationKey. После следующей синхронизации ключ будет
        /// уточнён до ИНН.
        /// </summary>
        private static void BackfillOrganizationKeys(SQLiteConnection conn)
        {
            try
            {
                using (var cmd = new SQLiteCommand(@"
UPDATE Documents
SET OurOrganizationKey = 'NAME:' || TRIM(OurOrganizationFullName)
WHERE (OurOrganizationKey IS NULL OR TRIM(OurOrganizationKey) = '')
  AND OurOrganizationFullName IS NOT NULL
  AND TRIM(OurOrganizationFullName) <> '';", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"BackfillOrganizationKeys failed: {ex.Message}");
            }
        }

        private static void TryCreateIndex(SQLiteConnection conn, string name, string sql)
        {
            try
            {
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"TryCreateIndex({name}) failed: {ex.Message}");
            }
        }

        private static void Exec(SQLiteConnection conn, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }
    }
}