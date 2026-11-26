using System;

namespace SbisEtrn.Data.Entities
{
    /// <summary>
    /// Сущность настройки приложения (ключ-значение) для хранения в SQLite.
    /// </summary>
    public class SettingEntity
    {
        /// <summary>
        /// Имя настройки (первичный ключ).
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Значение настройки в виде строки.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Дата последнего изменения (UTC).
        /// </summary>
        public DateTime UpdatedUtc { get; set; }
    }
}