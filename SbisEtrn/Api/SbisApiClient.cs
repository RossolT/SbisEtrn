using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using SbisEtrn.Models;

namespace SbisEtrn.Api
{
    public class SbisApiClient : ISbisApiClient, IDisposable
    {
        private readonly HttpClient _http;
        private readonly SbisApiSettings _settings;
        private readonly JsonSerializerSettings _serializerSettings;
        private bool _disposed;

        public SbisApiClient(HttpClient http, SbisApiSettings settings)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _serializerSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                DateTimeZoneHandling = DateTimeZoneHandling.Local
            };
            _serializerSettings.Converters.Add(new FlexibleDateTimeConverter());
        }

        // ================================================================
        // Аутентификация
        // ================================================================

        public async Task<AuthResponse> AuthByCertAsync(string certificateThumbprint)
        {
            if (string.IsNullOrWhiteSpace(certificateThumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.",
                    nameof(certificateThumbprint));

            Logger.Info($"=== Аутентификация. Отпечаток: {certificateThumbprint} ===");

            var cert = CertificateHelper.FindByThumbprint(certificateThumbprint);
            if (cert == null)
            {
                Logger.Error("Сертификат не найден в хранилище.");
                throw new InvalidOperationException(
                    "Сертификат с указанным отпечатком не найден в хранилище.");
            }

            Logger.Info($"Сертификат найден: {cert.Subject}");

            string certBase64 = Convert.ToBase64String(cert.RawData);

            var parameters = new
            {
                Сертификат = new { ДвоичныеДанные = certBase64 }
            };

            var request = new JsonRpcRequest
            {
                Method = _settings.AuthMethodName,
                Params = parameters,
                Id = 1
            };

            var json = JsonConvert.SerializeObject(request, _serializerSettings);

            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                string body;
                try
                {
                    using (var httpResponse = await _http.PostAsync(_settings.AuthUrl, content)
                        .ConfigureAwait(false))
                    {
                        body = await httpResponse.Content.ReadAsStringAsync()
                            .ConfigureAwait(false);

                        Logger.Http(_settings.AuthMethodName, _settings.AuthUrl, json,
                            (int)httpResponse.StatusCode, body);
                    }
                }
                catch (HttpRequestException ex)
                {
                    Logger.Http(_settings.AuthMethodName, _settings.AuthUrl, json, 0, null, ex);
                    throw new SbisApiException(-1, "Ошибка сети при обращении к API СБИС.", ex);
                }
                catch (TaskCanceledException ex)
                {
                    Logger.Http(_settings.AuthMethodName, _settings.AuthUrl, json, 0, null, ex);
                    throw new SbisApiException(-1, "Превышено время ожидания ответа API СБИС.", ex);
                }

                if (string.IsNullOrWhiteSpace(body))
                    throw new SbisApiException(-1, "Пустой ответ от сервера СБИС.");

                string encryptedToken = null;
                try
                {
                    var rpc = JsonConvert.DeserializeObject<JsonRpcResponse>(
                        body, _serializerSettings);

                    if (rpc != null && !rpc.IsSuccess)
                        throw new SbisApiException(rpc.Error.Code,
                            rpc.Error.Message ?? "Неизвестная ошибка API СБИС.");

                    if (rpc?.Result != null)
                        encryptedToken = rpc.Result.ToString();
                }
                catch (JsonException)
                {
                    // Не JSON — «сырая» строка с зашифрованным ID сессии.
                }

                if (string.IsNullOrWhiteSpace(encryptedToken))
                    encryptedToken = body.Trim('"');

                string sessionId = DecryptSessionId(encryptedToken, cert);
                Logger.Info($"Аутентификация успешна. SessionId: {sessionId}");
                return new AuthResponse { SessionId = sessionId };
            }
        }

        public async Task LogoutAsync(string sessionId)
        {
            await CallAsync(_settings.LogoutMethodName, new { }, sessionId)
                .ConfigureAwait(false);
        }

        // ================================================================
        // Список документов (полная синхронизация)
        // ================================================================

        public async Task<DocumentListResponse> GetIncomingDocumentsAsync(
            string sessionId, DateTime dateFrom, DateTime dateTo)
        {
            var allDocuments = new List<Document>();
            JToken nextPosition = null;
            int pageNumber = 0;
            const int pageSize = 100;

            do
            {
                var parameters = new Dictionary<string, object>
                {
                    ["Фильтр"] = new Dictionary<string, object>
                    {
                        ["ДатаС"] = dateFrom.ToString("dd.MM.yyyy"),
                        ["ДатаПо"] = dateTo.ToString("dd.MM.yyyy"),
                        ["Тип"] = "ConsignmentNote",
                        ["Навигация"] = BuildNavigation(nextPosition, pageSize, pageNumber)
                    }
                };

                Logger.Info($"--- СБИС.СписокДокументов, страница {pageNumber + 1} ---");

                JToken result = await CallAsync(
                    "СБИС.СписокДокументов", parameters, sessionId)
                    .ConfigureAwait(false);

                var page = ParseDocumentList(result);
                allDocuments.AddRange(page.Documents);

                JToken nav = result["Навигация"];
                bool hasMore = IsYes(nav?["ЕстьЕще"]);
                nextPosition = nav?["СледующаяПозиция"];

                Logger.Info(
                    $"Страница {pageNumber + 1}: получено {page.Documents.Count}, " +
                    $"есть ещё: {(hasMore ? "да" : "нет")}");

                pageNumber++;
                if (!hasMore || nextPosition == null) break;
                if (pageNumber > 100)
                {
                    Logger.Warn("Превышен лимит страниц (100) — прерываем пагинацию.");
                    break;
                }
            }
            while (true);

            return new DocumentListResponse
            {
                Documents = allDocuments,
                TotalCount = allDocuments.Count,
                HasMore = false,
                NextPosition = null
            };
        }

        private static bool IsYes(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return false;
            var s = token.ToString().Trim();
            return s.Equals("Да", StringComparison.OrdinalIgnoreCase)
                || s.Equals("true", StringComparison.OrdinalIgnoreCase)
                || s == "1";
        }

        private static Dictionary<string, object> BuildNavigation(
            JToken nextPosition, int pageSize, int pageNumber)
        {
            var nav = new Dictionary<string, object>
            {
                ["РазмерСтраницы"] = pageSize,
                ["Страница"] = pageNumber
            };
            if (nextPosition != null && nextPosition.Type != JTokenType.Null)
                nav["СледующаяПозиция"] = nextPosition;
            return nav;
        }

        // ================================================================
        // Скачивание XML
        // ================================================================

        public async Task<XmlDownloadResult> DownloadXmlAsync(
            string fileLink, string sessionId)
        {
            if (string.IsNullOrWhiteSpace(fileLink))
                return null;

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, fileLink))
                {
                    if (!string.IsNullOrEmpty(sessionId))
                        request.Headers.Add("X-SBISSessionID", sessionId);

                    HttpResponseMessage response;
                    try
                    {
                        response = await _http.SendAsync(request).ConfigureAwait(false);
                    }
                    catch (HttpRequestException ex)
                    {
                        Logger.Warn($"Ошибка загрузки XML: {ex.Message}");
                        return null;
                    }
                    catch (TaskCanceledException ex)
                    {
                        Logger.Warn($"Таймаут загрузки XML: {ex.Message}");
                        return null;
                    }

                    using (response)
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            Logger.Warn($"Загрузка XML вернула {(int)response.StatusCode} " +
                                        $"({response.ReasonPhrase})");
                            return null;
                        }

                        byte[] rawBytes = await response.Content.ReadAsByteArrayAsync()
                            .ConfigureAwait(false);

                        string fileName = null;
                        var disposition = response.Content.Headers.ContentDisposition;
                        if (disposition != null)
                            fileName = disposition.FileName?.Trim('"');

                        string xml = DecodeXml(rawBytes, response);
                        Logger.Debug($"XML (первые 200): " +
                                     $"{xml.Substring(0, Math.Min(200, xml.Length))}");

                        var result = new XmlDownloadResult
                        {
                            RawBytes = rawBytes,
                            FileName = fileName,
                            DecodedXml = xml,
                            Data = SbisApiClientParser.Parse(xml)
                        };

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Не удалось скачать XML: {fileLink}", ex);
                return null;
            }
        }

        public async Task<string> DownloadAndExtractDeliveryAddressAsync(
            string fileLink, string sessionId)
        {
            var result = await DownloadXmlAsync(fileLink, sessionId).ConfigureAwait(false);
            return result?.Data?.DeliveryAddress;
        }

        private static string DecodeXml(byte[] bytes, HttpResponseMessage response)
        {
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);

            var charset = response.Content.Headers.ContentType?.CharSet;
            if (!string.IsNullOrWhiteSpace(charset))
            {
                try
                {
                    var enc = Encoding.GetEncoding(charset.Trim('"', '\'', ' '));
                    return enc.GetString(bytes);
                }
                catch (ArgumentException) { }
            }

            var declared = DetectXmlEncoding(bytes);
            if (declared != null)
            {
                try { return declared.GetString(bytes); }
                catch (ArgumentException) { }
            }

            return Encoding.GetEncoding(1251).GetString(bytes);
        }

        private static Encoding DetectXmlEncoding(byte[] bytes)
        {
            int len = Math.Min(bytes.Length, 512);
            var ascii = Encoding.ASCII.GetString(bytes, 0, len);
            int idx = ascii.IndexOf("encoding=", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return null;

            idx += "encoding=".Length;
            if (idx >= ascii.Length) return null;

            char quote = ascii[idx];
            if (quote != '"' && quote != '\'') return null;

            int end = ascii.IndexOf(quote, idx + 1);
            if (end < 0) return null;

            string name = ascii.Substring(idx + 1, end - idx - 1).Trim();
            if (string.IsNullOrEmpty(name)) return null;

            try { return Encoding.GetEncoding(name); }
            catch (ArgumentException) { return null; }
        }

        // ================================================================
        // Детали документа
        // ================================================================

        public async Task<DocumentDetails> ReadDocumentAsync(
            string sessionId, string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                throw new ArgumentException("Не указан идентификатор документа.",
                    nameof(documentId));

            var parameters = new
            {
                Документ = new { Идентификатор = documentId },
                ДопПоля = "Расширение,ЭПД"
            };

            JToken result = await CallAsync(
                _settings.ReadDocumentMethodName, parameters, sessionId)
                .ConfigureAwait(false);

            JToken detailsToken = result["Документ"] ?? result;

            var details = detailsToken.ToObject<DocumentDetails>(
                JsonSerializer.Create(_serializerSettings));

            if (details == null)
                throw new SbisApiException(-1, "Пустой ответ при чтении документа.");

            return details;
        }

        // ================================================================
        // Действия (подписание титулов) — идём на tms.saby.ru
        // ================================================================

        // ================================================================
        // Действия (подписание титулов) — идём на tms.saby.ru
        // ================================================================

        /// <summary>
        /// Подготовка действия. Структура запроса — по примеру из документации:
        /// {
        ///   "Документ": {
        ///     "Идентификатор": "...",
        ///     "Этап": {
        ///       "Действие": {
        ///         "Название": "Погружен",
        ///         "Комментарий": "...",          // опционально
        ///         "Сертификат": { "Отпечаток": "..." }
        ///       }
        ///     }
        ///   }
        /// }
        /// </summary>
        /// <summary>
        /// Подготовка действия. Структура — по документации ЭТрН:
        ///   Документ.Этап.Название       — название этапа
        ///   Документ.Этап.Действие.Название    — название перехода
        ///   Документ.Этап.Действие.Сертификат.Отпечаток
        /// </summary>
        /// <summary>
        /// Подготовка действия. Структура по документации ЭТрН:
        ///   Документ.Этап.Действие.Название    — название перехода
        ///   Документ.Этап.Действие.Сертификат.Отпечаток
        /// Название этапа сервер определяет сам по имени перехода.
        /// </summary>
        public async Task<ActionPrepareResponse> PrepareActionAsync(
            string sessionId,
            string documentId,
            string action,
            string certificateThumbprint,
            string comment = null)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                throw new ArgumentException("Не указан идентификатор документа.",
                    nameof(documentId));
            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("Не указано действие.", nameof(action));
            if (string.IsNullOrWhiteSpace(certificateThumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.",
                    nameof(certificateThumbprint));

            var parameters = new
            {
                Документ = new
                {
                    Идентификатор = documentId,
                    Этап = new
                    {
                        Действие = new
                        {
                            Название = action,
                            Комментарий = comment,
                            Сертификат = new
                            {
                                Отпечаток = CertificateHelper.NormalizeThumbprint(
                                    certificateThumbprint)
                            }
                        }
                    }
                }
            };

            JToken result = await CallAsync(
                _settings.PrepareActionMethodName,
                parameters,
                sessionId,
                _settings.EtrnUrl).ConfigureAwait(false);

            var response = result.ToObject<ActionPrepareResponse>(
                JsonSerializer.Create(_serializerSettings));

            if (response == null)
                throw new SbisApiException(-1, "Пустой ответ при подготовке действия.");

            return response;
        }
        /// <summary>
        /// Выполнить действие с подписанным хешем. Структура по аналогии с
        /// ПодготовитьДействие — всё вложено в "Документ".
        /// </summary>
        /// <summary>
        /// Выполнить действие с подписанным хешем.
        /// Структура запроса — по примеру из документации:
        /// {
        ///   "Документ": {
        ///     "Идентификатор": "...",
        ///     "Этап": {
        ///       "Действие": [
        ///         {
        ///           "Название": "Погружен",
        ///           "Сертификат": {
        ///             "Отпечаток": "...",
        ///             "Ключ": { "Тип": "Клиентский" }
        ///           }
        ///         }
        ///       ],
        ///       "Вложение": [
        ///         {
        ///           "Идентификатор": "...",
        ///           "Подпись": [
        ///             { "Файл": { "ДвоичныеДанные": "<base64>" } }
        ///           ]
        ///         }
        ///       ]
        ///     }
        ///   }
        /// }
        /// </summary>
        public async Task ExecuteActionAsync(string sessionId, ActionExecuteRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.DocumentId))
                throw new ArgumentException("Не указан идентификатор документа.",
                    nameof(request));
            if (string.IsNullOrWhiteSpace(request.Action))
                throw new ArgumentException("Не указано действие.", nameof(request));
            if (string.IsNullOrWhiteSpace(request.CertificateThumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.",
                    nameof(request));

            var parameters = new
            {
                Документ = new
                {
                    Идентификатор = request.DocumentId,
                    Этап = new
                    {
                        // Действие — массив из одного объекта.
                        Действие = new object[]
                        {
                            new
                            {
                                Название = request.Action,
                                Сертификат = new
                                {
                                    Отпечаток = CertificateHelper.NormalizeThumbprint(
                                        request.CertificateThumbprint),
                                    Ключ = new { Тип = "Клиентский" }
                                }
                            }
                        },
                        // Вложение — массив, подпись вложена внутрь каждого вложения.
                        Вложение = string.IsNullOrWhiteSpace(request.AttachmentId)
                            ? null
                            : new object[]
                            {
                                new
                                {
                                    Идентификатор = request.AttachmentId,
                                    Подпись = string.IsNullOrWhiteSpace(request.SignatureBase64)
                                        ? null
                                        : new object[]
                                        {
                                            new
                                            {
                                                Файл = new
                                                {
                                                    ДвоичныеДанные = request.SignatureBase64
                                                }
                                            }
                                        }
                                }
                            }
                    }
                }
            };

            await CallAsync(
                _settings.ExecuteActionMethodName,
                parameters,
                sessionId,
                _settings.EtrnUrl).ConfigureAwait(false);
        }

        /// <summary>
        /// Загружает вложение (титул Т3) в существующий документ ЭТрН.
        /// Метод: СБИС.ЗаписатьВложение
        /// URL:   https://online.sbis.ru/service/?srv=1
        /// 
        /// Структура по документации:
        /// {
        ///   "params": {
        ///     "Документ": {
        ///       "Идентификатор": "...",
        ///       "Вложение": [
        ///         { "Файл": { "ДвоичныеДанные": "<base64>", "Имя": "...xml" } }
        ///       ]
        ///     }
        ///   }
        /// }
        /// </summary>
        public async Task WriteAttachmentAsync(string sessionId, WriteAttachmentRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.DocumentId))
                throw new ArgumentException("Не указан идентификатор документа.", nameof(request));
            if (string.IsNullOrWhiteSpace(request.XmlBase64))
                throw new ArgumentException("Не переданы двоичные данные вложения.", nameof(request));

            string fileName = string.IsNullOrWhiteSpace(request.FileName)
                ? $"ON_TRNACLGRPO_{Guid.NewGuid():N}.xml"
                : request.FileName;

            var parameters = new
            {
                Документ = new
                {
                    Идентификатор = request.DocumentId,
                    Вложение = new[]
                    {
                        new
                        {
                            Файл = new
                            {
                                ДвоичныеДанные = request.XmlBase64,
                                Имя = fileName
                            }
                        }
                    }
                }
            };

            JToken result = await CallAsync(
                "СБИС.ЗаписатьВложение",
                parameters,
                sessionId,
                _settings.BaseUrl).ConfigureAwait(false);

            string preview = result.ToString(Formatting.None);
            if (preview.Length > 400) preview = preview.Substring(0, 400) + "...";

            Logger.Info($"СБИС.ЗаписатьВложение вернул: {preview}");
        }

        // ================================================================
        // Инкрементальная синхронизация — СБИС.СписокИзменений (tms.saby.ru)
        // ================================================================

        public async Task<DocumentChangesResponse> GetChangesAsync(
            string sessionId,
            DateTime fromLocal,
            DateTime toLocal,
            string lastEventId = null)
        {
            var allEvents = new List<DocumentChangeEvent>();
            int pageNumber = 0;
            string currentEventId = lastEventId;

            do
            {
                // Формат даты по документации ЭТрН — через точки:
                // "ДД.ММ.ГГГГ ЧЧ.ММ.СС"
                var filter = new Dictionary<string, object>
                {
                    ["Тип"] = "ConsignmentNote",
                    ["ДатаВремяС"] = fromLocal.ToString("dd.MM.yyyy HH.mm.ss"),
                    ["ДатаВремяПо"] = toLocal.ToString("dd.MM.yyyy HH.mm.ss"),
                    ["ПолныйСертификатЭП"] = "Нет",
                    ["ДопПоля"] = "Стороны,ТекущиеЭтапы",
                    ["Направление"] = "Входящий",
                    ["Навигация"] = new { РазмерСтраницы = "50" }
                };

                if (!string.IsNullOrWhiteSpace(currentEventId))
                    filter["ИдентификаторСобытия"] = currentEventId;

                var parameters = new
                {
                    Фильтр = filter
                    
                };

                Logger.Info($"--- СБИС.СписокИзменений, страница {pageNumber + 1} ---");

                JToken result = await CallAsync(
                  _settings.ListChangesMethodName,
                  parameters,
                  sessionId,
                  _settings.EtrnUrl).ConfigureAwait(false);

                var page = ParseChanges(result);
                if (page.Events != null && page.Events.Count > 0)
                    allEvents.AddRange(page.Events);

                Logger.Info($"Страница {pageNumber + 1}: получено " +
                            $"{page.Events?.Count ?? 0}, есть ещё: " +
                            $"{(page.HasMore ? "да" : "нет")}");

                if (!page.HasMore) break;

                currentEventId = page.NextEventId;
                if (string.IsNullOrWhiteSpace(currentEventId))
                {
                    Logger.Warn("Навигация утверждает, что есть ещё страницы, " +
                                "но ИдентификаторСобытия пуст. Прерываем.");
                    break;
                }

                pageNumber++;
                if (pageNumber > 100)
                {
                    Logger.Warn("Превышен лимит страниц (100) — прерываем пагинацию.");
                    break;
                }
            }
            while (true);

            return new DocumentChangesResponse
            {
                Events = allEvents,
                Navigation = new NavigationInfo
                {
                    HasMore = "Нет",
                    PageSize = "50"
                }
            };
        }

        private static DocumentChangesResponse ParseChanges(JToken result)
        {
            var response = new DocumentChangesResponse();

            var documents = result["Документ"] as JArray;
            if (documents != null)
            {
                var serializer = JsonSerializer.Create(new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                foreach (var doc in documents)
                {
                    var docId = (string)doc["Идентификатор"];
                    var docNumber = (string)doc["Номер"];
                    var docDate = ParseApiDate(doc["Дата"]);
                    var docState = doc["Состояние"];
                    var docStateKod = docState != null ? (string)docState["Код"] : null;
                    var docStateNam = docState != null ? (string)docState["Название"] : null;
                    var docTransportCodes = ParseTransportCodes(doc["КодПеревозки"]);

                    OrganizationInfo org = null;
                    var orgToken = doc["НашаОрганизация"];
                    if (orgToken != null && orgToken.Type == JTokenType.Object)
                    {
                        try
                        {
                            org = orgToken.ToObject<OrganizationInfo>(serializer);
                        }
                        catch
                        {
                            // Организация не обязательна для обновления статуса.
                        }
                    }

                    var events = doc["Событие"] as JArray;
                    if (events == null) continue;

                    foreach (var ev in events)
                    {
                        var item = ev.ToObject<DocumentChangeEvent>(serializer);
                        if (item == null) continue;

                        item.DocumentId = docId;
                        item.DocumentNumber = docNumber;
                        item.DocumentDate = docDate;
                        item.DocumentStateCode = docStateKod;
                        item.DocumentStateName = docStateNam;
                        item.DocumentOrganizationKey = org?.Key;
                        item.DocumentOrganizationFullName = org?.FullName;
                        item.TransportCodes = new List<TransportCode>(docTransportCodes);

                        response.Events.Add(item);
                    }
                }
            }

            var nav = result["Навигация"];
            response.Navigation = new NavigationInfo
            {
                HasMore = nav?["ЕстьЕще"]?.ToString() ?? "Нет",
                PageSize = nav?["РазмерСтраницы"]?.ToString() ?? "50",
                Page = nav?["Страница"]?.ToString() ?? "0"
            };

            // ID последнего события — для пагинации, если сервер поддерживает
            var last = response.Events.Count > 0
                ? response.Events[response.Events.Count - 1]
                : null;
            response.NextEventId = last?.Id;

            return response;
        }

        /// <summary>
        /// Разбирает массив "КодПеревозки" документа из ответа СБИС.СписокИзменений.
        /// API может вернуть как массив, так и одиночный объект.
        /// </summary>
        private static List<TransportCode> ParseTransportCodes(JToken token)
        {
            var result = new List<TransportCode>();
            if (token == null || token.Type == JTokenType.Null) return result;

            var items = token is JArray array ? array : new JArray(token);
            foreach (var item in items)
            {
                if (item == null || item.Type != JTokenType.Object) continue;

                result.Add(new TransportCode
                {
                    Code = (string)item["Код"],
                    TransitionName = (string)item["НазваниеПерехода"],
                    PhaseName = (string)item["НазваниеФазы"],
                    DateTimeRaw = (string)item["ДатаВремя"]
                });
            }

            return result;
        }

        private static DateTime? ParseApiDate(JToken token)
        {
            var raw = token?.ToString();
            if (string.IsNullOrWhiteSpace(raw)) return null;

            string[] formats = { "dd.MM.yyyy", "yyyy-MM-dd", "dd.MM.yyyy HH:mm:ss" };
            if (DateTime.TryParseExact(raw.Trim(), formats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var exact))
                return exact;

            return DateTime.TryParse(raw.Trim(), CultureInfo.GetCultureInfo("ru-RU"),
                DateTimeStyles.None, out var parsed)
                ? parsed
                : (DateTime?)null;
        }

        // ================================================================
        // Внутренние
        // ================================================================

        private Task<JToken> CallAsync(string method, object parameters, string sessionId)
            => CallAsync(method, parameters, sessionId, _settings.BaseUrl);

        private async Task<JToken> CallAsync(
            string method, object parameters, string sessionId, string url)
        {
            var request = new JsonRpcRequest
            {
                Method = method,
                Params = parameters,
                Id = 1
            };

            var json = JsonConvert.SerializeObject(request, _serializerSettings);

            Logger.Info($"=== Вызов {method} ===");
            Logger.Info($"URL: {url}");
            Logger.Info($"SessionId: {sessionId}");

            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                if (!string.IsNullOrEmpty(sessionId))
                    content.Headers.Add("X-SBISSessionID", sessionId);
                content.Headers.Add("X-API-Version", "2.3.1");

                string body;
                try
                {
                    using (var httpResponse = await _http.PostAsync(url, content)
                        .ConfigureAwait(false))
                    {
                        body = await httpResponse.Content.ReadAsStringAsync()
                            .ConfigureAwait(false);
                        Logger.Http(method, url, json,
                            (int)httpResponse.StatusCode, body);
                    }
                }
                catch (HttpRequestException ex)
                {
                    Logger.Http(method, url, json, 0, null, ex);
                    throw new SbisApiException(-1, "Ошибка сети при обращении к API СБИС.", ex);
                }
                catch (TaskCanceledException ex)
                {
                    Logger.Http(method, url, json, 0, null, ex);
                    throw new SbisApiException(-1, "Превышено время ожидания ответа API СБИС.", ex);
                }

                if (string.IsNullOrWhiteSpace(body))
                    throw new SbisApiException(-1, "Пустой ответ от сервера СБИС.");

                JsonRpcResponse response;
                try
                {
                    response = JsonConvert.DeserializeObject<JsonRpcResponse>(
                        body, _serializerSettings);
                }
                catch (JsonException ex)
                {
                    Logger.Error($"Не удалось разобрать JSON: {body}", ex);
                    throw new SbisApiException(-1,
                        $"Не удалось разобрать ответ API СБИС: {body}", ex);
                }

                if (response == null)
                    throw new SbisApiException(-1, "Не удалось разобрать ответ API СБИС.");

                if (!response.IsSuccess)
                    throw new SbisApiException(
                        response.Error.Code,
                        response.Error.Message ?? "Неизвестная ошибка API СБИС.");

                return response.Result ?? new JObject();
            }
        }

        private DocumentListResponse ParseDocumentList(JToken result)
        {
            var response = new DocumentListResponse();

            JToken docsToken = result["Документ"] ?? result["documents"] ?? result["items"];

            if (docsToken != null && docsToken.Type == JTokenType.Array)
            {
                var serializer = JsonSerializer.Create(_serializerSettings);
                foreach (var item in docsToken)
                {
                    var doc = item.ToObject<Document>(serializer);
                    if (doc != null && !string.IsNullOrWhiteSpace(doc.Id))
                        response.Documents.Add(doc);
                }
            }

            var navToken = result["Навигация"];
            if (navToken != null)
            {
                response.HasMore = string.Equals(
                    navToken.Value<string>("ЕстьЕще"), "Да",
                    StringComparison.OrdinalIgnoreCase);
                response.NextPosition = navToken["СледующаяПозиция"];
            }

            response.TotalCount = response.Documents.Count;
            return response;
        }

        private static string DecryptSessionId(string base64Encrypted, X509Certificate2 cert)
        {
            if (string.IsNullOrWhiteSpace(base64Encrypted))
                throw new SbisApiException(-1, "СБИС вернул пустой идентификатор сессии.");
            if (cert == null)
                throw new SbisApiException(-1,
                    "Не передан сертификат для расшифровки идентификатора сессии.");

            byte[] encrypted;
            try { encrypted = Convert.FromBase64String(base64Encrypted); }
            catch (FormatException ex)
            {
                throw new SbisApiException(-1,
                    "Идентификатор сессии не является корректной Base64-строкой.", ex);
            }

            try
            {
                var envelopedCms = new EnvelopedCms();
                envelopedCms.Decode(encrypted);
                envelopedCms.Decrypt(new X509Certificate2Collection(cert));
                return Encoding.UTF8.GetString(envelopedCms.ContentInfo.Content);
            }
            catch (System.Security.Cryptography.CryptographicException ex)
            {
                throw new SbisApiException(-1,
                    "Не удалось расшифровать идентификатор сессии. " +
                    "Убедитесь, что установлен КриптоПро CSP и у сертификата " +
                    "есть закрытый ключ. Детали: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new SbisApiException(-1,
                    "Ошибка при расшифровке идентификатора сессии: " + ex.Message, ex);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _http?.Dispose();
            _disposed = true;
        }
    }
}