using System;

namespace SbisEtrn.Data.Entities
{
    /// <summary>
    /// Организация, документы которой есть в локальном кэше.
    /// Используется для выбора текущей организации в списке накладных.
    /// </summary>
    public class OrganizationEntity
    {
        /// <summary>Ключ организации: "INN:&lt;ИНН&gt;" или "NAME:&lt;наименование&gt;".</summary>
        public string Key { get; set; }

        /// <summary>Полное наименование организации.</summary>
        public string Name { get; set; }

        /// <summary>Количество документов организации в локальном кэше.</summary>
        public int DocumentsCount { get; set; }

        /// <summary>ИНН организации (если известен из ключа).</summary>
        public string Inn =>
            !string.IsNullOrWhiteSpace(Key)
            && Key.StartsWith("INN:", StringComparison.OrdinalIgnoreCase)
                ? Key.Substring(4)
                : null;

        public string DisplayName =>
            string.IsNullOrWhiteSpace(Name)
                ? Key
                : Helpers.ShortNameFormatter.Shorten(Name);

        public override string ToString() => DisplayName;
    }
}
