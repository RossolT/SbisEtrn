using SbisEtrn.Api;
using SbisEtrn.Data.Entities;
using SbisEtrn.Data.Repositories;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using SbisEtrn.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SbisEtrn.Services
{
    public class DocumentService
    {
        private readonly ISbisApiClient _api;
        private readonly IDocumentRepository _repository;
        private readonly AuthService _auth;
        private readonly CryptoService _crypto;

        public DocumentService(
            ISbisApiClient api,
            IDocumentRepository repository,
            AuthService auth,
            CryptoService crypto)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            _crypto = crypto ?? throw new ArgumentNullException(nameof(crypto));
        }

        // ================================================================
        // Кэш
        // ================================================================

        public Task<IEnumerable<DocumentEntity>> GetFromCacheAsync(
            DateTime from, DateTime to,
            string deliveryAddressMask = null,
            bool onlyAwaiting = false,
            string organizationKey = null,
            string organizationName = null)
            => _repository.GetFilteredAsync(from, to, deliveryAddressMask,
                onlyAwaiting, organizationKey, organizationName);

        /// <summary>
        /// Возвращает список организаций, документы которых есть в локальном кэше.
        /// </summary>
        public Task<IEnumerable<OrganizationEntity>> GetOrganizationsAsync()
            => _repository.GetOrganizationsAsync();

        /// <summary>
        /// Возвращает URL карточки документа в Saby (СсылкаДляНашаОрганизация).
        /// </summary>
        public async Task<string> GetDocumentUrlAsync(string documentId)
        {
            var entity = await _repository.GetByIdAsync(documentId).ConfigureAwait(false);
            if (entity == null)
                throw new InvalidOperationException("Документ не найден в локальном кэше.");

            if (string.IsNullOrWhiteSpace(entity.DocumentUrl))
                throw new InvalidOperationException(
                    "У документа нет ссылки. Обновите данные из API " +
                    "(кнопка «Обновить из API»).");

            return entity.DocumentUrl;
        }



        // ================================================================
        // Детали документа
        // ================================================================

        public async Task<DocumentDetails> LoadDetailsAsync(string documentId)
        {
            var entity = await _repository.GetByIdAsync(documentId).ConfigureAwait(false);
            if (entity == null)
                throw new InvalidOperationException("Документ не найден в локальном кэше.");

            var details = new DocumentDetails
            {
                Id = entity.Id,
                Number = entity.Number,
                DocumentDate = entity.DocumentDate == DateTime.MinValue
                    ? (DateTime?)null : entity.DocumentDate,
                Direction = entity.Direction,
                Type = "ConsignmentNote",
                Status = entity.Status,
                LoadingAddress = entity.LoadingAddress,
                DeliveryAddress = entity.DeliveryAddress
            };

            var cached = await _repository.GetXmlCacheAsync(documentId).ConfigureAwait(false);
            if (cached != null && cached.XmlGzip != null && cached.XmlGzip.Length > 0)
            {
                try
                {
                    string xml = Decompress(cached.XmlGzip);
                    var parsed = SbisApiClientParser.Parse(xml);
                    if (parsed != null)
                    {
                        details.LoadingAddress = parsed.LoadingAddress;
                        details.DeliveryAddress = parsed.DeliveryAddress;

                        details.ShipperName = parsed.ShipperName;
                        details.ShipperInn = parsed.ShipperInn;
                        details.CarrierName = parsed.CarrierName;
                        details.CarrierInn = parsed.CarrierInn;
                        details.ConsigneeName = parsed.ConsigneeName;
                        details.ConsigneeInn = parsed.ConsigneeInn;

                        details.CargoName = parsed.CargoName;
                        details.GrossWeight = parsed.GrossWeight;
                        details.PackageCount = parsed.PackageCount;
                        details.CargoValue = parsed.CargoValue;

                        details.DriverName = parsed.DriverName;
                        details.DriverLicense = parsed.DriverLicense;
                        details.VehicleBrand = parsed.VehicleBrand;
                        details.VehicleNumber = parsed.VehicleNumber;

                        details.Contractor = new ContractorInfo
                        {
                            Type = "ЮЛ",
                            Ul = new UlInfo
                            {
                                Name = parsed.ShipperName,
                                FullName = parsed.ShipperName,
                                Inn = parsed.ShipperInn
                            }
                        };
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Не удалось распарсить кэш XML для {documentId}: {ex.Message}");
                }
            }

            if (string.IsNullOrEmpty(details.DeliveryAddress))
                details.DeliveryAddress = entity.DeliveryAddress;
            if (string.IsNullOrEmpty(details.LoadingAddress))
                details.LoadingAddress = entity.LoadingAddress;

            if (details.Contractor == null && entity.Contractor != null)
            {
                details.Contractor = new ContractorInfo
                {
                    Type = "ЮЛ",
                    Ul = new UlInfo
                    {
                        Name = entity.Contractor,
                        Inn = entity.ContractorInn
                    }
                };
            }

            if (details.ShipperName == null) details.ShipperName = entity.ShipperName;
            if (details.ShipperInn == null) details.ShipperInn = entity.ShipperInn;
            if (details.CarrierName == null) details.CarrierName = entity.CarrierName;
            if (details.CarrierInn == null) details.CarrierInn = entity.CarrierInn;

            return details;
        }

        // ================================================================
        // Приёмка груза (Т3)
        // ================================================================

        public async Task AcceptCargoAsync(
            string documentId,
            string certificateThumbprint,
            string action = T3XmlBuilder.ActionFull,
            string comment = null,
            T3XmlBuilder.AcceptanceData acceptanceData = null)
        {
            _auth.EnsureAuthenticated();

            if (string.IsNullOrWhiteSpace(documentId))
                throw new ArgumentException("Не указан идентификатор документа.",
                    nameof(documentId));
            if (string.IsNullOrWhiteSpace(certificateThumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.",
                    nameof(certificateThumbprint));

            Logger.Info($"--- Приёмка: документ={documentId}, действие='{T3XmlBuilder.GetActionDisplayName(action)}' ({action}) ---");

            if (acceptanceData != null)
            {
                Logger.Info("Шаг 1: формирование XML Т3...");
                await WriteT3XmlAsync(documentId, acceptanceData).ConfigureAwait(false);
                Logger.Info("Шаг 1: XML Т3 загружен в Saby.");
            }
            else
            {
                Logger.Warn("AcceptanceData не передан — пропускаем загрузку Т3.");
            }

            Logger.Info("Шаг 2: ПодготовитьДействие...");
            var prepared = await _api.PrepareActionAsync(
                _auth.SessionId,
                documentId,
                action,
                certificateThumbprint,
                comment).ConfigureAwait(false);

            var attachments = prepared?.AttachmentsToSign ?? new List<PrepareAttachment>();
            if (attachments.Count == 0)
                throw new InvalidOperationException(
                    "СБИС не вернул вложений для подписи. Проверьте действие.");

            var first = attachments[0];
            Logger.Info($"  Вложение: Id={first.Id}, " +
                        $"RequiresSignature={first.RequiresSignature}, Хеш={first.Hash}");

            if (!first.RequiresSignature || string.IsNullOrWhiteSpace(first.Hash))
            {
                Logger.Info("Вложение не требует подписи — выполняем действие без неё.");

                var reqNoSign = new ActionExecuteRequest
                {
                    DocumentId = documentId,
                    Action = action,
                    CertificateThumbprint = certificateThumbprint,
                    AttachmentId = null,
                    SignatureBase64 = null
                };

                await _api.ExecuteActionAsync(_auth.SessionId, reqNoSign)
                    .ConfigureAwait(false);
            }
            else
            {
                Logger.Info($"Шаг 3: подпись хеша {first.Hash}...");
                string signatureBase64 = _crypto.SignHash(
                    first.Hash, certificateThumbprint);

                Logger.Info("Шаг 4: ВыполнитьДействие...");
                var request = new ActionExecuteRequest
                {
                    DocumentId = documentId,
                    Action = action,
                    CertificateThumbprint = certificateThumbprint,
                    AttachmentId = first.Id,
                    SignatureBase64 = signatureBase64
                };

                await _api.ExecuteActionAsync(_auth.SessionId, request)
                    .ConfigureAwait(false);
            }

            await _repository.UpdateStatusAsync(documentId, action)
                .ConfigureAwait(false);

            Logger.Info($"Приёмка выполнена: {documentId}");
        }

        // ================================================================
        // Загрузка XML Т3
        // ================================================================

        public async Task WriteT3XmlAsync(string documentId,
            T3XmlBuilder.AcceptanceData data)
        {
            var cache = await _repository.GetXmlCacheAsync(documentId)
                .ConfigureAwait(false);
            if (cache?.XmlGzip == null || cache.XmlGzip.Length == 0)
                throw new InvalidOperationException(
                    "В кэше нет XML исходного документа. Выполните синхронизацию.");

            string t1Xml = Decompress(cache.XmlGzip);
            var t1 = ExtractT1Data(t1Xml);

            Logger.Info($"Из Т1 прочитано: " +
                        $"Мест={t1.PackageCount}, " +
                        $"Брутто={t1.GrossWeight}, " +
                        $"Адрес='{t1.UnloadingAddress}'");

            var entity = await _repository.GetByIdAsync(documentId)
                .ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(t1.UnloadingAddress))
            {
                Logger.Info("В Т1 нет адреса доставки — берём из БД.");
                t1.UnloadingAddress = entity?.DeliveryAddress;
            }

            // При полной приёмке — берём данные из Т1.
            if (data.Action == T3XmlBuilder.ActionFull)
            {
                if (data.AcceptedPackages <= 0 && t1.PackageCount > 0)
                    data.AcceptedPackages = t1.PackageCount;

                if (data.AcceptedGrossWeight <= 0m && t1.GrossWeight > 0m)
                    data.AcceptedGrossWeight = t1.GrossWeight;
            }

            if (string.IsNullOrWhiteSpace(data.StateComment))
                data.StateComment = "ОК";

            string consigneeFullName = ExtractConsigneeFullName(t1Xml);

            if (string.IsNullOrWhiteSpace(consigneeFullName))
            {
                Logger.Info("В Т1 нет НаимОрг/НазваниеПолное — берём из БД.");
                consigneeFullName = entity?.OurOrganizationFullName;
            }

            if (string.IsNullOrWhiteSpace(consigneeFullName))
            {
                throw new InvalidOperationException(
                    "Не удалось определить полное наименование грузополучателя. " +
                    "Проверьте, что документ полностью синхронизирован.");
            }

            if (string.IsNullOrWhiteSpace(t1.UnloadingAddress))
            {
                throw new InvalidOperationException(
                    "Не удалось определить адрес доставки для блока АдрВыгруз.");
            }

            FillSignerFromCertificate(data);

            Logger.Info($"Реквизиты для Т3: " +
                        $"АдресВыгрузки='{t1.UnloadingAddress}', " +
                        $"НаимЭконСубСост='{consigneeFullName}', " +
                        $"Подписант='{data.SignerLastName} {data.SignerFirstName} {data.SignerMiddleName}', " +
                        $"Мест={data.AcceptedPackages}, " +
                        $"Брутто={data.AcceptedGrossWeight}, " +
                        $"Состояние='{data.StateComment}', " +
                        $"Прибытие={data.ArrivalDateTime:dd.MM.yyyy HH:mm}, " +
                        $"Убытие={data.DepartureDateTime:dd.MM.yyyy HH:mm}");

            byte[] bytes = T3XmlBuilder.BuildBytes(t1, data, consigneeFullName);

            Logger.Info($"XML Т3 сформирован: {bytes.Length} байт.");

            string preview = Encoding.GetEncoding(1251).GetString(bytes);
            if (preview.Length > 700) preview = preview.Substring(0, 700) + "...";
            Logger.Debug($"XML Т3 (первые 700): {preview}");

            string base64 = Convert.ToBase64String(bytes);
            Logger.Info($"base64 готов, {base64.Length} символов.");

            await _api.WriteAttachmentAsync(_auth.SessionId, new WriteAttachmentRequest
            {
                DocumentId = documentId,
                FileName = $"ON_TRNACLGRPO_{Guid.NewGuid():N}.xml",
                XmlBase64 = base64
            }).ConfigureAwait(false);

            Logger.Info($"Т3 загружен для документа {documentId}.");
        }

        // ================================================================
        // Извлечение полей из Т1
        // ================================================================

        /// <summary>
        /// Читает реквизиты Т1 (количество мест, вес брутто и др.) из
        /// закэшированного XML документа.
        /// </summary>
        public async Task<T1Data> GetT1DataFromCacheAsync(string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId)) return null;

            var cache = await _repository.GetXmlCacheAsync(documentId)
                .ConfigureAwait(false);
            if (cache?.XmlGzip == null || cache.XmlGzip.Length == 0)
                return null;

            try
            {
                string t1Xml = Decompress(cache.XmlGzip);
                return ExtractT1Data(t1Xml);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось прочитать Т1 из кэша для {documentId}: {ex.Message}");
                return null;
            }
        }

        private static T1Data ExtractT1Data(string t1Xml)
        {
            return new T1Data
            {
                UidTrn = ExtractUidTrn(t1Xml),
                NumberTrn = ExtractNumberTrn(t1Xml),
                DateTrn = ExtractDateTrn(t1Xml),
                UnloadingAddress = ExtractUnloadingAddress(t1Xml),
                PackageCount = ExtractPackageCount(t1Xml),
                GrossWeight = ExtractGrossWeight(t1Xml)
            };
        }

        private static string ExtractUidTrn(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СодИнфГО");
                return node?.Attribute("УИД_ТрН")?.Value;
            }
            catch { return null; }
        }

        private static string ExtractNumberTrn(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СодИнфГО");
                return node?.Attribute("НомерТрН")?.Value;
            }
            catch { return null; }
        }

        private static DateTime ExtractDateTrn(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СодИнфГО");
                string raw = node?.Attribute("ДатаТрН")?.Value;
                if (DateTime.TryParse(raw, out var dt)) return dt;
            }
            catch { }
            return DateTime.Today;
        }

        private static string ExtractUnloadingAddress(string xml)
        {
            try
            {
                return SbisApiClientParser.ExtractAddress(
                    XDocument.Parse(xml), "АдресДостГр");
            }
            catch { return null; }
        }

        private static string ExtractConsigneeFullName(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "РекИдентГП");
                if (node == null) return null;

                // ЮЛ: <ИдСв><СвЮЛУч ИННЮЛ=... НаимОрг=... НазваниеПолное=... /></ИдСв>
                var el = node.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СвЮЛУч");
                if (el != null)
                {
                    string full = (string)el.Attribute("НазваниеПолное");
                    if (!string.IsNullOrWhiteSpace(full)) return full.Trim();

                    string shortName = (string)el.Attribute("НаимОрг");
                    if (!string.IsNullOrWhiteSpace(shortName)) return shortName.Trim();
                }

                var idSv = node.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "ИдСв") ?? node;

                // ИП: <СвИП ИННФЛ=... ОГРНИП=...><ФИО Фамилия=... Имя=... Отчество=... /></СвИП>
                var ip = idSv.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СвИП");
                if (ip != null)
                {
                    string fio = ExtractFio(ip);
                    if (!string.IsNullOrWhiteSpace(fio)) return "ИП " + fio;
                }

                // ФЛ: <СвФЛ ...> / <СвФЛУч ...>
                var fl = idSv.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "СвФЛ"
                                      || e.Name.LocalName == "СвФЛУч");
                if (fl != null)
                {
                    string fio = ExtractFio(fl);
                    if (!string.IsNullOrWhiteSpace(fio)) return fio;
                }

                return null;
            }
            catch { return null; }
        }

        /// <summary>
        /// ФИО из вложенного элемента &lt;ФИО&gt; или из атрибутов самого элемента
        /// (Фамилия / Имя / Отчество).
        /// </summary>
        private static string ExtractFio(XElement owner)
        {
            var fio = owner.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "ФИО");

            string last = ((string)fio?.Attribute("Фамилия")
                           ?? (string)owner.Attribute("Фамилия"))?.Trim();
            string first = ((string)fio?.Attribute("Имя")
                            ?? (string)owner.Attribute("Имя"))?.Trim();
            string middle = ((string)fio?.Attribute("Отчество")
                             ?? (string)owner.Attribute("Отчество"))?.Trim();

            string result = string.Join(" ", new[] { last, first, middle }
                .Where(p => !string.IsNullOrWhiteSpace(p)));

            return string.IsNullOrWhiteSpace(result) ? null : result;
        }

        private static int ExtractPackageCount(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "ОпГруз");
                if (node == null) return 0;

                string raw = (string)node.Attribute("КолМестГр");
                return int.TryParse(raw, out var v) ? v : 0;
            }
            catch { return 0; }
        }

        private static decimal ExtractGrossWeight(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);
                var node = doc.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "ПлМасГруз");
                if (node == null) return 0m;

                string raw = (string)node.Attribute("МасБрутЗнач");
                return SbisApiClientParser.TryParseDecimal(raw, out var value) ? value : 0m;
            }
            catch { return 0m; }
        }

        // Методы ExtractNetWeight и ExtractVolume удалены.

        // ================================================================
        // ФИО подписанта
        // ================================================================

        private void FillSignerFromCertificate(T3XmlBuilder.AcceptanceData data)
        {
            try
            {
                string thumb = Program.AppServices.SettingsService
                    .Current.CertificateThumbprint;
                if (string.IsNullOrWhiteSpace(thumb)) return;

                var cert = CertificateHelper.FindByThumbprint(thumb);
                if (cert == null) return;

                string cn = ExtractCn(cert.Subject);
                if (string.IsNullOrWhiteSpace(cn)) return;

                var parts = cn.Split(new[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 1) data.SignerLastName = parts[0];
                if (parts.Length >= 2) data.SignerFirstName = parts[1];
                if (parts.Length >= 3) data.SignerMiddleName = parts[2];
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось получить ФИО из сертификата: {ex.Message}");
            }
        }

        private static string ExtractCn(string subject)
        {
            if (string.IsNullOrEmpty(subject)) return null;
            foreach (var part in subject.Split(','))
            {
                var trimmed = part.Trim();
                if (trimmed.StartsWith("CN=", StringComparison.OrdinalIgnoreCase))
                    return trimmed.Substring(3).Trim();
            }
            return null;
        }

        // ================================================================
        // Вспомогательное
        // ================================================================

        private static string Decompress(byte[] gzip)
        {
            using (var ms = new MemoryStream(gzip))
            using (var gz = new GZipStream(ms, CompressionMode.Decompress))
            using (var sr = new StreamReader(gz, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }
    }
}