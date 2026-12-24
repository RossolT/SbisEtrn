using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SbisEtrn.Data.Entities;

namespace SbisEtrn.Data.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        private static readonly int[] CompletedStateCodes = { 4, 7 };

        // 27 колонок — ровно столько же параметров в VALUES.
        private const string SelectColumns = @"
            Id, Number, DocumentDate, Status, StateCode, Contractor,
            ContractorInn, DeliveryAddress, Direction, LastSyncUtc,
            LoadingAddress, ShipperName, ShipperInn,
            CarrierName, CarrierInn, Kind, XmlCachedUtc,
            TransportCode, TransportPhase, TransportTransition,
            PackageCount, GrossWeight, CargoName,
            OurOrganizationFullName, OurOrganizationKey, PdfLink, DocumentUrl";

        private readonly SbisEtrnDbContext _context;

        public DocumentRepository(SbisEtrnDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ================================================================
        // Выборка
        // ================================================================

        public Task<IEnumerable<DocumentEntity>> GetByPeriodAsync(DateTime from, DateTime to)
            => GetFilteredAsync(from, to, null, false);

        public Task<IEnumerable<DocumentEntity>> GetByDeliveryAddressAsync(string addressMask)
            => GetFilteredAsync(DateTime.MinValue, DateTime.MaxValue, addressMask, false);

        public Task<IEnumerable<DocumentEntity>> GetFilteredAsync(
            DateTime from, DateTime to, string addressMask, bool onlyAwaiting,
            string organizationKey = null, string organizationName = null)
        {
            return _context.ExecuteAsync<IEnumerable<DocumentEntity>>(conn =>
            {
                var result = new List<DocumentEntity>();

                var sql = "SELECT " + SelectColumns + " FROM Documents WHERE 1=1";

                if (from > DateTime.MinValue)
                    sql += " AND DocumentDate >= @from";
                if (to < DateTime.MaxValue)
                    sql += " AND DocumentDate <= @to";

                if (onlyAwaiting)
                {
                    var placeholders = string.Join(", ",
                        CompletedStateCodes.Select((_, i) => "@sc" + i));
                    sql += $" AND StateCode NOT IN ({placeholders})";
                }

                if (!string.IsNullOrWhiteSpace(organizationKey))
                {
                    sql += " AND (OurOrganizationKey = @orgKey";
                    if (!string.IsNullOrWhiteSpace(organizationName))
                        sql += " OR OurOrganizationFullName = @orgName";
                    sql += ")";
                }

                sql += " ORDER BY DocumentDate DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (from > DateTime.MinValue)
                        cmd.Parameters.AddWithValue("@from",
                            from.ToString(DateFormat, CultureInfo.InvariantCulture));
                    if (to < DateTime.MaxValue)
                        cmd.Parameters.AddWithValue("@to",
                            to.ToString(DateFormat, CultureInfo.InvariantCulture));

                    if (onlyAwaiting)
                    {
                        for (int i = 0; i < CompletedStateCodes.Length; i++)
                            cmd.Parameters.AddWithValue("@sc" + i, CompletedStateCodes[i]);
                    }

                    if (!string.IsNullOrWhiteSpace(organizationKey))
                    {
                        cmd.Parameters.AddWithValue("@orgKey", organizationKey.Trim());
                        if (!string.IsNullOrWhiteSpace(organizationName))
                            cmd.Parameters.AddWithValue("@orgName", organizationName.Trim());
                    }

                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            result.Add(Map(reader));
                }

                if (!string.IsNullOrWhiteSpace(addressMask))
                {
                    var mask = addressMask.Trim().ToLowerInvariant();
                    result = result.Where(d =>
                        ContainsIgnoreCase(d.DeliveryAddress, mask) ||
                        ContainsIgnoreCase(d.LoadingAddress, mask)).ToList();
                }

                return result;
            });
        }

        private static bool ContainsIgnoreCase(string value, string lowerMask)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.ToLowerInvariant().IndexOf(lowerMask,
                StringComparison.Ordinal) >= 0;
        }

        public Task<DocumentEntity> GetByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Не указан идентификатор документа.", nameof(id));

            return _context.ExecuteAsync<DocumentEntity>(conn =>
            {
                var sql = "SELECT " + SelectColumns + " FROM Documents WHERE Id = @id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                        return reader.Read() ? Map(reader) : null;
                }
            });
        }

        public Task<IEnumerable<OrganizationEntity>> GetOrganizationsAsync()
        {
            return _context.ExecuteAsync<IEnumerable<OrganizationEntity>>(conn =>
            {
                var rows = new List<OrganizationEntity>();
                const string sql = @"
SELECT OurOrganizationKey, OurOrganizationFullName, COUNT(*) AS Cnt
FROM Documents
WHERE OurOrganizationKey IS NOT NULL AND TRIM(OurOrganizationKey) <> ''
GROUP BY OurOrganizationKey, OurOrganizationFullName";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new OrganizationEntity
                        {
                            Key = (reader["OurOrganizationKey"] as string)?.Trim(),
                            Name = (reader["OurOrganizationFullName"] as string)?.Trim(),
                            DocumentsCount = reader["Cnt"] != DBNull.Value
                                ? Convert.ToInt32(reader["Cnt"])
                                : 0
                        });
                    }
                }

                // В кэше могут встретиться старые записи с ключом NAME: и новые
                // с ключом INN:, относящиеся к одной организации. Объединяем их
                // по полному наименованию, отдавая предпочтение ключу с ИНН.
                var result = rows
                    .Where(r => r.Key.StartsWith("INN:", StringComparison.OrdinalIgnoreCase))
                    .GroupBy(r => r.Key, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new OrganizationEntity
                    {
                        Key = g.First().Key,
                        Name = g.Select(r => r.Name)
                            .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))
                            ?? g.First().Key,
                        DocumentsCount = g.Sum(r => r.DocumentsCount)
                    })
                    .ToList();

                var legacyGroups = rows
                    .Where(r => !r.Key.StartsWith("INN:", StringComparison.OrdinalIgnoreCase))
                    .GroupBy(r => r.Key, StringComparer.OrdinalIgnoreCase);

                foreach (var g in legacyGroups)
                {
                    var key = g.First().Key;
                    var name = g.Select(r => r.Name)
                        .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
                    int count = g.Sum(r => r.DocumentsCount);

                    var merged = !string.IsNullOrWhiteSpace(name)
                        ? result.FirstOrDefault(o => string.Equals(
                            (o.Name ?? string.Empty).Trim(), name.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                        : null;

                    if (merged != null)
                    {
                        merged.DocumentsCount += count;
                    }
                    else
                    {
                        result.Add(new OrganizationEntity
                        {
                            Key = key,
                            Name = name ?? key,
                            DocumentsCount = count
                        });
                    }
                }

                return result
                    .OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            });
        }

        // ================================================================
        // Запись — 27 колонок / 27 параметров
        // ================================================================

        public Task UpsertRangeAsync(IEnumerable<DocumentEntity> documents)
        {
            if (documents == null) throw new ArgumentNullException(nameof(documents));

            return _context.ExecuteAsync(conn =>
            {
                using (var tx = conn.BeginTransaction())
                {
                    foreach (var doc in documents)
                    {
                        if (doc == null || string.IsNullOrWhiteSpace(doc.Id)) continue;

                        // 27 колонок
                        const string sql = @"
INSERT INTO Documents
    (Id, Number, DocumentDate, Status, StateCode, Contractor, ContractorInn,
     DeliveryAddress, Direction, LastSyncUtc,
     LoadingAddress, ShipperName, ShipperInn, CarrierName, CarrierInn,
     Kind, XmlCachedUtc,
     TransportCode, TransportPhase, TransportTransition,
     PackageCount, GrossWeight, CargoName,
     OurOrganizationFullName, OurOrganizationKey, PdfLink, DocumentUrl)
VALUES
    (@id, @num, @date, @status, @scode, @contr, @inn,
     @addr, @dir, @sync,
     @laddr, @shn, @shinn, @carn, @carinn,
     @kind, @xcached,
     @tcode, @tphase, @ttrans,
     @pcount, @gweight, @cname,
     @ourorg, @orgkey, @pdflink, @docurl)
ON CONFLICT(Id) DO UPDATE SET
    Number                   = COALESCE(excluded.Number, Documents.Number),
    DocumentDate             = COALESCE(excluded.DocumentDate, Documents.DocumentDate),
    Status                   = COALESCE(excluded.Status, Documents.Status),
    StateCode                = CASE WHEN excluded.StateCode <> 0
                                    THEN excluded.StateCode
                                    ELSE Documents.StateCode END,
    Contractor               = COALESCE(excluded.Contractor, Documents.Contractor),
    ContractorInn            = COALESCE(excluded.ContractorInn, Documents.ContractorInn),
    DeliveryAddress          = COALESCE(excluded.DeliveryAddress, Documents.DeliveryAddress),
    Direction                = COALESCE(excluded.Direction, Documents.Direction),
    LoadingAddress           = COALESCE(excluded.LoadingAddress, Documents.LoadingAddress),
    ShipperName              = COALESCE(excluded.ShipperName, Documents.ShipperName),
    ShipperInn               = COALESCE(excluded.ShipperInn, Documents.ShipperInn),
    CarrierName              = COALESCE(excluded.CarrierName, Documents.CarrierName),
    CarrierInn               = COALESCE(excluded.CarrierInn, Documents.CarrierInn),
    Kind                     = COALESCE(excluded.Kind, Documents.Kind),
    XmlCachedUtc             = COALESCE(excluded.XmlCachedUtc, Documents.XmlCachedUtc),
    TransportCode            = COALESCE(excluded.TransportCode, Documents.TransportCode),
    TransportPhase           = COALESCE(excluded.TransportPhase, Documents.TransportPhase),
    TransportTransition      = COALESCE(excluded.TransportTransition, Documents.TransportTransition),
    PackageCount             = COALESCE(excluded.PackageCount, Documents.PackageCount),
    GrossWeight              = COALESCE(excluded.GrossWeight, Documents.GrossWeight),
    CargoName                = COALESCE(excluded.CargoName, Documents.CargoName),
    OurOrganizationFullName  = COALESCE(excluded.OurOrganizationFullName, Documents.OurOrganizationFullName),
    OurOrganizationKey       = COALESCE(excluded.OurOrganizationKey, Documents.OurOrganizationKey),
    PdfLink                  = COALESCE(excluded.PdfLink, Documents.PdfLink),
    DocumentUrl              = COALESCE(excluded.DocumentUrl, Documents.DocumentUrl),
    LastSyncUtc              = excluded.LastSyncUtc;";

                        using (var cmd = new SQLiteCommand(sql, conn, tx))
                        {
                            // 27 параметров — ровно по порядку колонок.
                            cmd.Parameters.AddWithValue("@id", doc.Id);
                            cmd.Parameters.AddWithValue("@num", (object)doc.Number ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@date",
                                doc.DocumentDate == DateTime.MinValue
                                    ? (object)DBNull.Value
                                    : doc.DocumentDate.ToString(DateFormat, CultureInfo.InvariantCulture));
                            cmd.Parameters.AddWithValue("@status", (object)doc.Status ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@scode", doc.StateCode);
                            cmd.Parameters.AddWithValue("@contr", (object)doc.Contractor ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@inn", (object)doc.ContractorInn ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@addr", (object)doc.DeliveryAddress ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@dir", (object)doc.Direction ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@sync",
                                doc.LastSyncUtc.ToString(DateFormat, CultureInfo.InvariantCulture));
                            cmd.Parameters.AddWithValue("@laddr", (object)doc.LoadingAddress ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@shn", (object)doc.ShipperName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@shinn", (object)doc.ShipperInn ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@carn", (object)doc.CarrierName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@carinn", (object)doc.CarrierInn ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@kind", (object)doc.Kind ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@xcached",
                                doc.XmlCachedUtc.HasValue
                                    ? (object)doc.XmlCachedUtc.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
                                    : DBNull.Value);
                            cmd.Parameters.AddWithValue("@tcode", (object)doc.TransportCode ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tphase", (object)doc.TransportPhase ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ttrans", (object)doc.TransportTransition ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@pcount",
                                doc.PackageCount.HasValue ? (object)doc.PackageCount.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@gweight",
                                doc.GrossWeight.HasValue ? (object)doc.GrossWeight.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@cname", (object)doc.CargoName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ourorg",
                                (object)doc.OurOrganizationFullName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@orgkey",
                                (object)doc.OurOrganizationKey ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@pdflink",
                                (object)doc.PdfLink ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@docurl", (object)doc.DocumentUrl ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            });
        }

        public Task UpdateStatusAsync(string id, string status)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Не указан идентификатор документа.", nameof(id));

            return _context.ExecuteAsync(conn =>
            {
                const string sql = @"UPDATE Documents
                                     SET Status = @status, LastSyncUtc = @sync
                                     WHERE Id = @id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sync",
                        DateTime.UtcNow.ToString(DateFormat, CultureInfo.InvariantCulture));
                    cmd.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Обновить у уже закэшированных документов сведения об изменении
        /// (статус, код состояния, этап перевозки). Новые записи не создаются:
        /// документы, отсутствующие в кэше, будут загружены полной синхронизацией.
        /// </summary>
        /// <returns>Количество фактически обновлённых записей.</returns>
        public Task<int> UpdateFromChangesAsync(IEnumerable<DocumentEntity> documents)
        {
            if (documents == null) throw new ArgumentNullException(nameof(documents));

            return _context.ExecuteAsync(conn =>
            {
                var list = documents
                    .Where(d => d != null && !string.IsNullOrWhiteSpace(d.Id))
                    .ToList();
                if (list.Count == 0) return 0;

                const string sql = @"
UPDATE Documents
SET Number                  = COALESCE(@num, Number),
    Status                  = COALESCE(@status, Status),
    StateCode               = CASE WHEN @scode <> 0 THEN @scode ELSE StateCode END,
    TransportCode           = COALESCE(@tcode, TransportCode),
    TransportPhase          = COALESCE(@tphase, TransportPhase),
    TransportTransition     = COALESCE(@ttrans, TransportTransition),
    OurOrganizationFullName = COALESCE(@ourorg, OurOrganizationFullName),
    OurOrganizationKey      = COALESCE(@orgkey, OurOrganizationKey),
    LastSyncUtc             = @sync
WHERE Id = @id;";

                int updated = 0;
                using (var tx = conn.BeginTransaction())
                {
                    foreach (var doc in list)
                    {
                        using (var cmd = new SQLiteCommand(sql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", doc.Id);
                            cmd.Parameters.AddWithValue("@num", (object)doc.Number ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@status", (object)doc.Status ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@scode", doc.StateCode);
                            cmd.Parameters.AddWithValue("@tcode", (object)doc.TransportCode ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tphase", (object)doc.TransportPhase ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ttrans", (object)doc.TransportTransition ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ourorg", (object)doc.OurOrganizationFullName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@orgkey", (object)doc.OurOrganizationKey ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@sync",
                                doc.LastSyncUtc == DateTime.MinValue
                                    ? DateTime.UtcNow.ToString(DateFormat, CultureInfo.InvariantCulture)
                                    : doc.LastSyncUtc.ToString(DateFormat, CultureInfo.InvariantCulture));
                            updated += cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                return updated;
            });
        }

        public Task ClearAsync()
        {
            return _context.ExecuteAsync(conn =>
            {
                using (var cmd = new SQLiteCommand(
                    "DELETE FROM Documents; DELETE FROM XmlCache;", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // ================================================================
        // Кэш XML
        // ================================================================

        public Task<XmlCacheEntity> GetXmlCacheAsync(string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                return Task.FromResult<XmlCacheEntity>(null);

            return _context.ExecuteAsync<XmlCacheEntity>(conn =>
            {
                const string sql = @"SELECT DocumentId, FileName, SourceLink,
                                            XmlGzip, DownloadedUtc
                                     FROM XmlCache WHERE DocumentId = @id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", documentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        return new XmlCacheEntity
                        {
                            DocumentId = reader["DocumentId"] as string,
                            FileName = reader["FileName"] as string,
                            SourceLink = reader["SourceLink"] as string,
                            XmlGzip = reader["XmlGzip"] as byte[],
                            DownloadedUtc = ParseDate(reader["DownloadedUtc"] as string)
                        };
                    }
                }
            });
        }

        public Task SaveXmlCacheAsync(XmlCacheEntity cache)
        {
            if (cache == null) throw new ArgumentNullException(nameof(cache));
            if (string.IsNullOrWhiteSpace(cache.DocumentId))
                throw new ArgumentException("Не указан идентификатор документа.", nameof(cache));

            return _context.ExecuteAsync(conn =>
            {
                const string sql = @"
INSERT INTO XmlCache (DocumentId, FileName, SourceLink, XmlGzip, DownloadedUtc)
VALUES (@id, @name, @link, @data, @date)
ON CONFLICT(DocumentId) DO UPDATE SET
    FileName      = excluded.FileName,
    SourceLink    = excluded.SourceLink,
    XmlGzip       = excluded.XmlGzip,
    DownloadedUtc = excluded.DownloadedUtc;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", cache.DocumentId);
                    cmd.Parameters.AddWithValue("@name", (object)cache.FileName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@link", (object)cache.SourceLink ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@data", cache.XmlGzip ?? Array.Empty<byte>());
                    cmd.Parameters.AddWithValue("@date",
                        (cache.DownloadedUtc == default ? DateTime.UtcNow : cache.DownloadedUtc)
                        .ToString(DateFormat, CultureInfo.InvariantCulture));
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public Task<bool> HasXmlCacheAsync(string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                return Task.FromResult(false);

            return _context.ExecuteAsync(conn =>
            {
                using (var cmd = new SQLiteCommand(
                    "SELECT 1 FROM XmlCache WHERE DocumentId = @id LIMIT 1;", conn))
                {
                    cmd.Parameters.AddWithValue("@id", documentId);
                    return cmd.ExecuteScalar() != null;
                }
            });
        }

        // ================================================================
        // Маппинг — 27 колонок
        // ================================================================

        private static DocumentEntity Map(SQLiteDataReader r)
        {
            return new DocumentEntity
            {
                Id = r["Id"] as string,
                Number = r["Number"] as string,
                DocumentDate = ParseDate(r["DocumentDate"] as string),
                Status = r["Status"] as string,
                StateCode = r["StateCode"] != DBNull.Value
                    ? Convert.ToInt32(r["StateCode"])
                    : 0,
                Contractor = r["Contractor"] as string,
                ContractorInn = r["ContractorInn"] as string,
                DeliveryAddress = r["DeliveryAddress"] as string,
                Direction = r["Direction"] as string,
                LastSyncUtc = ParseDate(r["LastSyncUtc"] as string),
                LoadingAddress = r["LoadingAddress"] as string,
                ShipperName = r["ShipperName"] as string,
                ShipperInn = r["ShipperInn"] as string,
                CarrierName = r["CarrierName"] as string,
                CarrierInn = r["CarrierInn"] as string,
                Kind = r["Kind"] as string,
                XmlCachedUtc = ParseNullableDate(r["XmlCachedUtc"] as string),
                TransportCode = r["TransportCode"] as string,
                TransportPhase = r["TransportPhase"] as string,
                TransportTransition = r["TransportTransition"] as string,
                PackageCount = r["PackageCount"] != DBNull.Value
                    ? (int?)Convert.ToInt32(r["PackageCount"]) : null,
                GrossWeight = r["GrossWeight"] != DBNull.Value
                    ? (decimal?)Convert.ToDecimal(r["GrossWeight"]) : null,
                CargoName = r["CargoName"] as string,
                OurOrganizationFullName = r["OurOrganizationFullName"] as string,
                OurOrganizationKey = r["OurOrganizationKey"] as string,
                DocumentUrl = r["DocumentUrl"] as string,
                PdfLink = r["PdfLink"] as string
            };
        }

        private static DateTime ParseDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DateTime.MinValue;
            return DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dt) ? dt : DateTime.MinValue;
        }

        private static DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;
        }
    }
}