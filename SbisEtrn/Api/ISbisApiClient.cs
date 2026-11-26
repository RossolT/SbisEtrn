using System;
using System.Threading.Tasks;
using SbisEtrn.Models;

namespace SbisEtrn.Api
{
    public interface ISbisApiClient
    {
        // ---------- Аутентификация ----------
        Task<AuthResponse> AuthByCertAsync(string certificateThumbprint);
        Task LogoutAsync(string sessionId);

        // ---------- Список документов (полная синхронизация) ----------
        Task<DocumentListResponse> GetIncomingDocumentsAsync(
            string sessionId, DateTime dateFrom, DateTime dateTo);

        // ---------- Детали документа ----------
        Task<DocumentDetails> ReadDocumentAsync(string sessionId, string documentId);

        // ---------- Скачивание XML ----------
        Task<XmlDownloadResult> DownloadXmlAsync(string fileLink, string sessionId);
        Task<string> DownloadAndExtractDeliveryAddressAsync(string fileLink, string sessionId);

        // ---------- Действия (подписание титулов) ----------
        /// <summary>
        /// Подготовка действия: получить хеш вложения для подписи.
        /// Идёт на tms.saby.ru.
        /// </summary>
        Task<ActionPrepareResponse> PrepareActionAsync(
            string sessionId,
            string documentId,
            string action,
            string certificateThumbprint,
            string comment = null);

        /// <summary>
        /// Выполнить действие с подписанным хешем.
        /// Идёт на tms.saby.ru.
        /// </summary>
        Task ExecuteActionAsync(string sessionId, ActionExecuteRequest request);

        /// <summary>
        /// Загрузить вложение (титул Т3) в существующий документ.
        /// Идёт на online.sbis.ru.
        /// </summary>
        Task WriteAttachmentAsync(string sessionId, WriteAttachmentRequest request);

        // ---------- Инкрементальная синхронизация ----------
        Task<DocumentChangesResponse> GetChangesAsync(
            string sessionId,
            DateTime fromLocal,
            DateTime toLocal,
            string lastEventId = null);
    }
}