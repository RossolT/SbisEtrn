using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    public class Document
    {
        [JsonProperty("Идентификатор")]
        public string Id { get; set; }

        [JsonProperty("Номер")]
        public string Number { get; set; }

        [JsonProperty("Дата")]
        public DateTime? DocumentDate { get; set; }

        [JsonProperty("Состояние")]
        public DocumentState State { get; set; }

        [JsonProperty("Направление")]
        public string Direction { get; set; }

        [JsonProperty("Тип")]
        public string Type { get; set; }

        [JsonProperty("Контрагент")]
        public ContractorInfo Contractor { get; set; }

        [JsonProperty("НашаОрганизация")]
        public OrganizationInfo OurOrganization { get; set; }

        [JsonProperty("СсылкаДляНашаОрганизация")]
        public string Link { get; set; }

        [JsonProperty("АдресДоставки")]
        public string DeliveryAddress { get; set; }

        [JsonProperty("Вложение")]
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();

        [JsonProperty("КодПеревозки")]
        public List<TransportCode> TransportCodes { get; set; } = new List<TransportCode>();

        // ---- Вычисляемые ----

        [JsonIgnore] public string ContractorName => Contractor?.Name;
        [JsonIgnore] public string ContractorInn => Contractor?.Inn;
        [JsonIgnore] public string Status => State?.Name;
        [JsonIgnore] public DateTime LastSyncUtc { get; set; }

        /// <summary>
        /// Полное наименование нашей организации из ответа API.
        /// Для ЮЛ — "СвЮЛ.НазваниеПолное" (или "Название"),
        /// для ИП/ФЛ — ФИО из "СвФЛ"/"СвИП" (с префиксом «ИП »).
        /// </summary>
        [JsonIgnore]
        public string OurOrganizationFullName => OurOrganization?.FullName;

        /// <summary>
        /// Стабильный ключ нашей организации (ИНН или полное наименование).
        /// </summary>
        [JsonIgnore]
        public string OurOrganizationKey => OurOrganization?.Key;

        [JsonIgnore]
        public string TransportCode =>
            TransportCodes != null && TransportCodes.Count > 0
                ? TransportCodes.Last().Code : null;

        [JsonIgnore]
        public string TransportPhase =>
            TransportCodes != null && TransportCodes.Count > 0
                ? TransportCodes.Last().PhaseName : null;

        [JsonIgnore]
        public string TransportTransition =>
            TransportCodes != null && TransportCodes.Count > 0
                ? TransportCodes.Last().TransitionName : null;

        [JsonIgnore]
        public string FileLink
        {
            get
            {
                if (Attachments == null || Attachments.Count == 0) return null;
                return Attachments[0]?.File?.Link;
            }
        }

        public string PdfLink
        {
            get
            {
                if (Attachments == null || Attachments.Count == 0) return null;
                return Attachments[0]?.LinkToPdf;
            }
        }
    }

    public class DocumentState
    {
        [JsonProperty("Код")] public int Code { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
        [JsonProperty("Описание")] public string Description { get; set; }
        [JsonProperty("Примечание")] public string Note { get; set; }
    }

    public class ContractorInfo
    {
        [JsonProperty("СвЮЛ")] public UlInfo Ul { get; set; }
        [JsonProperty("СвФЛ")] public FlInfo Fl { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }

        [JsonIgnore] public string Name => Ul?.Name ?? Fl?.FullName;
        [JsonIgnore] public string Inn => Ul?.Inn ?? Fl?.Inn;
    }

    public class UlInfo
    {
        [JsonProperty("Название")] public string Name { get; set; }
        [JsonProperty("НазваниеПолное")] public string FullName { get; set; }
        [JsonProperty("ИНН")] public string Inn { get; set; }
        [JsonProperty("КПП")] public string Kpp { get; set; }
        [JsonProperty("АдресЮридический")] public string LegalAddress { get; set; }
    }

    public class FlInfo
    {
        [JsonProperty("ИНН")] public string Inn { get; set; }
        [JsonProperty("Фамилия")] public string LastName { get; set; }
        [JsonProperty("Имя")] public string FirstName { get; set; }
        [JsonProperty("Отчество")] public string MiddleName { get; set; }
        [JsonIgnore]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}