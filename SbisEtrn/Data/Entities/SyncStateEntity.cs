using System;

namespace SbisEtrn.Data.Entities
{
    /// <summary>
    /// Сущность состояния синхронизации с API СБИС.
    /// </summary>
    public class SyncStateEntity
    {
        /// <summary>
        /// Ключ состояния (например, "LastIncomingSync").
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Значение (ISO-дата или другой маркер).
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Дата последнего обновления (UTC).
        /// </summary>
        public DateTime UpdatedUtc { get; set; }
    }
}