using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    public class DocumentDetails
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Номер")] public string Number { get; set; }
        [JsonProperty("Дата")] public DateTime? DocumentDate { get; set; }
        [JsonProperty("Направление")] public string Direction { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }
        [JsonProperty("Статус")] public string Status { get; set; }
        [JsonProperty("Состояние")] public DocumentState State { get; set; }
        [JsonProperty("Контрагент")] public ContractorInfo Contractor { get; set; }
        [JsonProperty("АдресПогрузки")] public string LoadingAddress { get; set; }
        [JsonProperty("АдресДоставки")] public string DeliveryAddress { get; set; }
        [JsonProperty("ДатаВремяПогрузки")] public DateTime? LoadingDateTime { get; set; }
        [JsonProperty("ДатаВремяРазгрузки")] public DateTime? UnloadingDateTime { get; set; }
        [JsonProperty("Водитель")] public DriverInfo Driver { get; set; }
        [JsonProperty("ТранспортноеСредство")] public VehicleInfo Vehicle { get; set; }
        [JsonProperty("Прицеп")] public string Trailer { get; set; }
        [JsonProperty("Груз")] public CargoInfo Cargo { get; set; }

        // ---- Заполняется из XML ----
        [JsonIgnore] public string ShipperName { get; set; }
        [JsonIgnore] public string ShipperInn { get; set; }
        [JsonIgnore] public string CarrierName { get; set; }
        [JsonIgnore] public string CarrierInn { get; set; }
        [JsonIgnore] public string ConsigneeName { get; set; }
        [JsonIgnore] public string ConsigneeInn { get; set; }

        // ---- Новые поля ----
        [JsonIgnore] public string CargoName { get; set; }
        [JsonIgnore] public decimal? GrossWeight { get; set; }
        [JsonIgnore] public int? PackageCount { get; set; }
        [JsonIgnore] public decimal? CargoValue { get; set; }
        [JsonIgnore] public string DriverName { get; set; }
        [JsonIgnore] public string DriverLicense { get; set; }
        [JsonIgnore] public string VehicleBrand { get; set; }
        [JsonIgnore] public string VehicleNumber { get; set; }

        // ---- Вычисляемые ----
        [JsonIgnore] public string ContractorName => Contractor?.Name;
        [JsonIgnore] public string ContractorInn => Contractor?.Inn;
    }

    public class OrganizationInfo
    {
        [JsonProperty("ИдентификаторБиллинга")] public string BillingId { get; set; }
        [JsonProperty("ИдентификаторИС")] public string IsId { get; set; }
        [JsonProperty("СвЮЛ")] public UlInfo Ul { get; set; }
        [JsonProperty("СвФЛ")] public FlInfo Fl { get; set; }
        [JsonProperty("СвИП")] public FlInfo Ip { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }

        [JsonIgnore]
        public string Inn
        {
            get
            {
                return NormalizeInn(Ul?.Inn)
                    ?? NormalizeInn(Fl?.Inn)
                    ?? NormalizeInn(Ip?.Inn);
            }
        }

        [JsonIgnore]
        public string Name
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Ul?.Name)) return Ul.Name.Trim();
                if (!string.IsNullOrWhiteSpace(Ul?.FullName)) return Ul.FullName.Trim();
                return FirstNonEmpty(Fl?.FullName, Ip?.FullName);
            }
        }

        /// <summary>
        /// Полное наименование организации (для Т3 и отображения).
        /// Для ИП/ФЛ добавляется префикс «ИП ».
        /// </summary>
        [JsonIgnore]
        public string FullName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Ul?.FullName)) return Ul.FullName.Trim();
                if (!string.IsNullOrWhiteSpace(Ul?.Name)) return Ul.Name.Trim();

                string personName = FirstNonEmpty(Fl?.FullName, Ip?.FullName);
                if (string.IsNullOrWhiteSpace(personName)) return null;

                bool isIp = Ip != null
                    || string.Equals(Type, "ИП", StringComparison.OrdinalIgnoreCase);
                return isIp && !personName.StartsWith("ИП ", StringComparison.OrdinalIgnoreCase)
                    ? "ИП " + personName
                    : personName;
            }
        }

        /// <summary>
        /// Стабильный ключ организации для фильтрации документов в локальном кэше.
        /// Приоритет — ИНН, иначе нормализованное полное наименование.
        /// </summary>
        [JsonIgnore]
        public string Key => BuildKey(Inn, FullName ?? Name);

        public static string BuildKey(string inn, string fullName)
        {
            string normalizedInn = NormalizeInn(inn);
            if (!string.IsNullOrWhiteSpace(normalizedInn))
                return "INN:" + normalizedInn;

            if (!string.IsNullOrWhiteSpace(fullName))
                return "NAME:" + fullName.Trim();

            return null;
        }

        public static string NormalizeInn(string inn)
        {
            if (string.IsNullOrWhiteSpace(inn)) return null;
            string result = inn.Trim().Replace(" ", string.Empty);
            return result.Length == 0 ? null : result;
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
            }
            return null;
        }
    }

    public class ResponsibleInfo
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Фамилия")] public string LastName { get; set; }
        [JsonProperty("Имя")] public string FirstName { get; set; }
        [JsonProperty("Отчество")] public string MiddleName { get; set; }
        [JsonIgnore] public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }

    public class DocumentEvent
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
        [JsonProperty("ДатаВремя")] public DateTime? DateTime { get; set; }
        [JsonProperty("Комментарий")] public string Comment { get; set; }
        [JsonProperty("Состояние")] public DocumentState State { get; set; }
    }

    public class ActionInfo
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
    }

    public class EventGroup
    {
        [JsonProperty("Код")] public string Code { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
        [JsonProperty("ДатаВремя")] public DateTime? DateTime { get; set; }
    }

    public class RegulationInfo
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
    }

    public class DriverInfo
    {
        [JsonProperty("Фамилия")] public string LastName { get; set; }
        [JsonProperty("Имя")] public string FirstName { get; set; }
        [JsonProperty("Отчество")] public string MiddleName { get; set; }
        [JsonProperty("ИНН")] public string Inn { get; set; }
        [JsonProperty("ВодительскоеУдостоверение")] public string LicenseNumber { get; set; }
        [JsonIgnore] public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }

    public class VehicleInfo
    {
        [JsonProperty("Марка")] public string Brand { get; set; }
        [JsonProperty("Номер")] public string Number { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }
    }

    public class CargoInfo
    {
        [JsonProperty("Наименование")] public string Name { get; set; }
        [JsonProperty("Вес")] public decimal? Weight { get; set; }
        [JsonProperty("Стоимость")] public decimal? Cost { get; set; }
        [JsonProperty("ЕдиницаИзмерения")] public string Unit { get; set; }
        [JsonProperty("КоличествоМест")] public int? PackageCount { get; set; }
    }
}