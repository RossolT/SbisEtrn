using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SbisEtrn.Api;
using SbisEtrn.Data.Entities;
using SbisEtrn.Data.Repositories;
using SbisEtrn.Helpers;
using SbisEtrn.Models;

namespace SbisEtrn.Services
{
    public class SyncService
    {
        private const string LastIncomingSyncKey = "LastIncomingSync";
        private const string LastChangesSyncKey = "LastChangesSync";

        private static readonly TimeSpan MinInterval = TimeSpan.FromMinutes(3);

        private readonly ISbisApiClient _api;
        private readonly IDocumentRepository _documents;
        private readonly ISettingsRepository _settings;
        private readonly AuthService _auth;

        /// <summary>
        /// Ключ единственной организации, документы которой вернул API
        /// при последней полной синхронизации (null, если организаций несколько
        /// или документов нет).
        /// </summary>
        public string LastSyncOrganizationKey { get; private set; }

        public SyncService(
            ISbisApiClient api,
            IDocumentRepository documents,
            ISettingsRepository settings,
            AuthService auth)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            _documents = documents ?? throw new ArgumentNullException(nameof(documents));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        }

        // ================================================================
        // Полная синхронизация — СБИС.СписокДокументов
        // ================================================================

        public async Task<int> SyncIncomingAsync(DateTime from, DateTime to, bool force = false)
        {
            Logger.Info($"========== SyncIncomingAsync ({from:dd.MM.yyyy} — {to:dd.MM.yyyy}, " +
                        $"force={force}) ==========");

            if (!force)
            {
                var last = await GetLastSyncAsync().ConfigureAwait(false);
                var sinceLast = DateTime.UtcNow - last;
                if (sinceLast >= TimeSpan.Zero && sinceLast < MinInterval)
                {
                    Logger.Info($"Синхронизация была {sinceLast.TotalSeconds:F0} сек назад — " +
                                $"пропускаем запрос к API.");
                    return 0;
                }
            }

            Logger.Info("Шаг 1: Проверка аутентификации...");
            _auth.EnsureAuthenticated();
            Logger.Info($"ОК. SessionId = {_auth.SessionId}");

            Logger.Info("Шаг 2: Запрос списка документов из API...");
            var response = await _api.GetIncomingDocumentsAsync(
                _auth.SessionId, from, to).ConfigureAwait(false);

            LastSyncOrganizationKey = ResolveSingleOrganizationKey(response);
            if (!string.IsNullOrWhiteSpace(LastSyncOrganizationKey))
                Logger.Info($"Организация из ответа API: {LastSyncOrganizationKey}");

            int apiCount = response?.Documents?.Count ?? 0;
            Logger.Info($"ОК. Получено документов: {apiCount}");

            if (apiCount == 0)
            {
                await SaveLastSyncAsync(DateTime.UtcNow).ConfigureAwait(false);
                return 0;
            }

            Logger.Info("Шаг 3: Маппинг в сущности БД...");
            var entities = MapToEntities(response.Documents);
            Logger.Info($"ОК. Сущностей: {entities.Count}");

            Logger.Info("Шаг 4: Запись в SQLite (upsert базовых полей)...");
            await _documents.UpsertRangeAsync(entities).ConfigureAwait(false);

            Logger.Info("Шаг 5: Обогащение из XML (с кэшированием)...");
            int enriched = await EnrichDocumentsFromXmlAsync(
                response.Documents, entities).ConfigureAwait(false);
            Logger.Info($"ОК. Обогащено XML: {enriched}");

            Logger.Info("Шаг 6: Сохранение отметки синхронизации...");
            await SaveLastSyncAsync(DateTime.UtcNow).ConfigureAwait(false);
            Logger.Info("ОК. Синхронизация завершена.");

            return entities.Count;
        }

        // ================================================================
        // Инкрементальная синхронизация — СБИС.СписокИзменений
        // ================================================================

        public async Task<int> SyncChangesAsync()
        {
            Logger.Info("========== SyncChangesAsync (СБИС.СписокИзменений) ==========");
            _auth.EnsureAuthenticated();

            DateTime fromLocal = await GetLastChangesSyncAsync().ConfigureAwait(false);
            DateTime toLocal = DateTime.Now;

            Logger.Info($"Период: с {fromLocal:dd.MM.yyyy HH:mm:ss} " +
                        $"по {toLocal:dd.MM.yyyy HH:mm:ss}");

            var changes = await _api.GetChangesAsync(
                _auth.SessionId, fromLocal, toLocal).ConfigureAwait(false);

            int eventCount = changes?.Events?.Count ?? 0;
            Logger.Info($"Получено событий: {eventCount}");

            if (eventCount == 0 || changes.Events == null)
            {
                await SaveLastChangesSyncAsync(toLocal).ConfigureAwait(false);
                return 0;
            }

            // СБИС.СписокИзменений возвращает не только само событие, но и
            // актуальные данные документа: "Состояние" (Код/Название) и
            // "КодПеревозки" (переход/фаза). Именно они являются статусом
            // документа, а не Название события или НазваниеПерехода.
            var updates = new Dictionary<string, DocumentEntity>(
                StringComparer.OrdinalIgnoreCase);
            var now = DateTime.UtcNow;
            int missingState = 0;

            foreach (var ev in changes.Events)
            {
                if (ev == null || string.IsNullOrWhiteSpace(ev.DocumentId))
                    continue;

                int.TryParse(ev.DocumentStateCode, out var stateCode);
                string stateName = string.IsNullOrWhiteSpace(ev.DocumentStateName)
                    ? null
                    : ev.DocumentStateName.Trim();
                if (stateName == null) missingState++;

                var lastCode = ev.TransportCodes?.LastOrDefault();

                updates[ev.DocumentId] = new DocumentEntity
                {
                    Id = ev.DocumentId,
                    Number = string.IsNullOrWhiteSpace(ev.DocumentNumber)
                        ? null : ev.DocumentNumber.Trim(),
                    DocumentDate = ev.DocumentDate ?? DateTime.MinValue,
                    Status = stateName,
                    StateCode = stateCode,
                    TransportCode = lastCode?.Code,
                    TransportPhase = lastCode?.PhaseName,
                    TransportTransition = lastCode?.TransitionName,
                    OurOrganizationFullName =
                        string.IsNullOrWhiteSpace(ev.DocumentOrganizationFullName)
                            ? null : ev.DocumentOrganizationFullName.Trim(),
                    OurOrganizationKey =
                        string.IsNullOrWhiteSpace(ev.DocumentOrganizationKey)
                            ? null : ev.DocumentOrganizationKey.Trim(),
                    LastSyncUtc = now
                };
            }

            if (missingState > 0)
                Logger.Warn($"У {missingState} событий нет данных о состоянии документа — " +
                            "статус существующих записей не изменится.");

            int updated = 0;
            if (updates.Count > 0)
            {
                Logger.Info($"Обновляем статус для {updates.Count} документов...");
                updated = await _documents.UpdateFromChangesAsync(updates.Values)
                    .ConfigureAwait(false);
                Logger.Info($"Обновлено в локальном кэше: {updated} из {updates.Count}");
            }

            await SaveLastChangesSyncAsync(toLocal).ConfigureAwait(false);

            Logger.Info("SyncChangesAsync завершён.");
            return updated;
        }

        // ================================================================
        // Отметки синхронизации
        // ================================================================

        public async Task<DateTime> GetLastSyncAsync()
        {
            var value = await _settings.GetValueAsync(LastIncomingSyncKey).ConfigureAwait(false);
            if (DateTime.TryParse(value, out var dt)) return dt;
            return DateTime.UtcNow.AddMonths(-1);
        }

        public async Task<DateTime> GetLastChangesSyncAsync()
        {
            var value = await _settings.GetValueAsync(LastChangesSyncKey).ConfigureAwait(false);
            if (DateTime.TryParse(value, out var dt)) return dt;
            return DateTime.Now.AddDays(-1);
        }

        private Task SaveLastSyncAsync(DateTime utc) =>
            _settings.SetValueAsync(LastIncomingSyncKey,
                utc.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));

        private Task SaveLastChangesSyncAsync(DateTime local) =>
            _settings.SetValueAsync(LastChangesSyncKey,
                local.ToString("yyyy-MM-dd HH:mm:ss"));

        private static string ResolveSingleOrganizationKey(DocumentListResponse response)
        {
            var documents = response?.Documents;
            if (documents == null || documents.Count == 0) return null;

            var keys = documents
                .Where(d => d?.OurOrganization != null)
                .Select(d => d.OurOrganizationKey)
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return keys.Count == 1 ? keys[0] : null;
        }

        // ================================================================
        // Маппинг и обогащение
        // ================================================================

        private static List<DocumentEntity> MapToEntities(IEnumerable<Document> documents)
        {
            var result = new List<DocumentEntity>();
            var now = DateTime.UtcNow;

            foreach (var doc in documents)
            {
                if (doc == null || string.IsNullOrWhiteSpace(doc.Id)) continue;

                result.Add(new DocumentEntity
                {
                    Id = doc.Id,
                    Number = doc.Number,
                    DocumentDate = doc.DocumentDate ?? DateTime.MinValue,
                    Status = doc.Status,
                    StateCode = doc.State?.Code ?? 0,
                    Contractor = null,
                    ContractorInn = null,
                    DeliveryAddress = null,
                    Direction = doc.Direction,
                    TransportCode = doc.TransportCode,
                    TransportPhase = doc.TransportPhase,
                    TransportTransition = doc.TransportTransition,
                    OurOrganizationFullName = doc.OurOrganizationFullName,
                    OurOrganizationKey = doc.OurOrganizationKey,
                    PdfLink = doc.PdfLink,
                    DocumentUrl = doc.Link,
                    LastSyncUtc = now
                });
            }

            return result;
        }

        private async Task<int> EnrichDocumentsFromXmlAsync(
            IEnumerable<Document> apiDocuments,
            IEnumerable<DocumentEntity> entities)
        {
            var session = _auth.SessionId;
            var map = apiDocuments
                .Where(d => d != null && !string.IsNullOrWhiteSpace(d.Id))
                .GroupBy(d => d.Id)
                .ToDictionary(g => g.Key, g => g.First());

            int enriched = 0;
            var touched = new List<DocumentEntity>();

            foreach (var entity in entities)
            {
                if (!map.TryGetValue(entity.Id, out var apiDoc)) continue;

                EtrnXmlData parsed = null;
                string decodedXml = null;
                string fileName = null;

                var cached = await _documents.GetXmlCacheAsync(entity.Id)
                    .ConfigureAwait(false);

                if (cached != null && cached.XmlGzip != null && cached.XmlGzip.Length > 0)
                {
                    try
                    {
                        decodedXml = Decompress(cached.XmlGzip);
                        parsed = SbisApiClientParser.Parse(decodedXml);
                        fileName = cached.FileName;
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Не удалось распаковать кэш XML для {entity.Id}: {ex.Message}");
                    }
                }

                if (parsed == null && !string.IsNullOrWhiteSpace(apiDoc.FileLink))
                {
                    try
                    {
                        var download = await _api.DownloadXmlAsync(
                            apiDoc.FileLink, session).ConfigureAwait(false);

                        if (download != null)
                        {
                            parsed = download.Data;
                            decodedXml = download.DecodedXml;
                            fileName = download.FileName;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Не удалось скачать XML для {entity.Id}: {ex.Message}");
                    }

                    if (parsed != null && decodedXml != null)
                    {
                        try
                        {
                            await _documents.SaveXmlCacheAsync(new XmlCacheEntity
                            {
                                DocumentId = entity.Id,
                                FileName = fileName,
                                SourceLink = apiDoc.FileLink,
                                XmlGzip = Compress(decodedXml),
                                DownloadedUtc = DateTime.UtcNow
                            }).ConfigureAwait(false);

                            entity.XmlCachedUtc = DateTime.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            Logger.Warn($"Не удалось сохранить кэш XML для {entity.Id}: {ex.Message}");
                        }
                    }
                }

                if (parsed == null) continue;

                // Перенос данных в сущность.
                entity.ShipperName = parsed.ShipperName;
                entity.ShipperInn = parsed.ShipperInn;
                entity.CarrierName = parsed.CarrierName;
                entity.CarrierInn = parsed.CarrierInn;
                entity.LoadingAddress = parsed.LoadingAddress;
                entity.DeliveryAddress = parsed.DeliveryAddress;
                entity.Contractor = parsed.ShipperName;
                entity.ContractorInn = parsed.ShipperInn;
                entity.Kind = "Грузоотправитель";

                // Груз.
                entity.PackageCount = parsed.PackageCount;
                entity.GrossWeight = parsed.GrossWeight;
                entity.CargoName = parsed.CargoName;

                touched.Add(entity);
                enriched++;
            }

            if (touched.Count > 0)
                await _documents.UpsertRangeAsync(touched).ConfigureAwait(false);

            return enriched;
        }

        private static string Decompress(byte[] gzip)
        {
            using (var ms = new MemoryStream(gzip))
            using (var gz = new GZipStream(ms, CompressionMode.Decompress))
            using (var sr = new StreamReader(gz, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        private static byte[] Compress(string text)
        {
            if (string.IsNullOrEmpty(text)) return Array.Empty<byte>();

            using (var ms = new MemoryStream())
            {
                using (var gz = new GZipStream(ms, CompressionLevel.Optimal,
                    leaveOpen: true))
                {
                    var bytes = Encoding.UTF8.GetBytes(text);
                    gz.Write(bytes, 0, bytes.Length);
                }
                return ms.ToArray();
            }
        }
    }
}