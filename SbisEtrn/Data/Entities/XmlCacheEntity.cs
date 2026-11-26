using System;

namespace SbisEtrn.Data.Entities
{
    /// <summary>
    /// Кэш исходного XML-файла титула ЭТрН (gzip в BLOB).
    /// Позволяет не скачивать один и тот же файл повторно и парсить его
    /// детали/адрес/контрагента офлайн.
    /// </summary>
    public class XmlCacheEntity
    {
        /// <summary>Идентификатор документа в СБИС.</summary>
        public string DocumentId { get; set; }

        /// <summary>Имя XML-файла (для диагностики).</summary>
        public string FileName { get; set; }

        /// <summary>Ссылка, с которой скачан файл (для инвалидации).</summary>
        public string SourceLink { get; set; }

        /// <summary>gzip-сжатое содержимое XML.</summary>
        public byte[] XmlGzip { get; set; }

        /// <summary>Дата загрузки (UTC).</summary>
        public DateTime DownloadedUtc { get; set; }
    }
}