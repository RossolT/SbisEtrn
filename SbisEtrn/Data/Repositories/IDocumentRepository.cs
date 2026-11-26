using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SbisEtrn.Data.Entities;

namespace SbisEtrn.Data.Repositories
{
    public interface IDocumentRepository
    {
        /// <summary>Получить документы за период.</summary>
        Task<IEnumerable<DocumentEntity>> GetByPeriodAsync(DateTime from, DateTime to);

        /// <summary>Получить документы по маске адреса доставки.</summary>
        Task<IEnumerable<DocumentEntity>> GetByDeliveryAddressAsync(string addressMask);

        /// <summary>
        /// Получить документы по периоду и маске адреса.
        /// </summary>
        /// <param name="from">Дата с.</param>
        /// <param name="to">Дата по.</param>
        /// <param name="addressMask">Маска адреса доставки или погрузки (LIKE).</param>
        /// <param name="onlyAwaiting">
        /// true — вернуть только документы, требующие действия с нашей стороны
        /// (StateCode не входит в список завершённых).
        /// </param>
        Task<IEnumerable<DocumentEntity>> GetFilteredAsync(
            DateTime from, DateTime to, string addressMask, bool onlyAwaiting);

        /// <summary>Получить документ по идентификатору.</summary>
        Task<DocumentEntity> GetByIdAsync(string id);

        /// <summary>Вставить или обновить набор документов (upsert).</summary>
        Task UpsertRangeAsync(IEnumerable<DocumentEntity> documents);

        /// <summary>Обновить статус документа.</summary>
        Task UpdateStatusAsync(string id, string status);

        /// <summary>Удалить все документы и кэш XML.</summary>
        Task ClearAsync();

        // ---------- Кэш XML ----------
        Task<XmlCacheEntity> GetXmlCacheAsync(string documentId);
        Task SaveXmlCacheAsync(XmlCacheEntity cache);
        Task<bool> HasXmlCacheAsync(string documentId);
    }
}