using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Ответ метода СБИС.СписокИзменений.
    /// </summary>
    public class DocumentChangesResponse
    {
        [JsonProperty("Событие")]
        public List<DocumentChangeEvent> Events { get; set; } = new List<DocumentChangeEvent>();

        [JsonProperty("Навигация")]
        public NavigationInfo Navigation { get; set; }

        [JsonIgnore]
        public bool HasMore => Navigation != null &&
            string.Equals(Navigation.HasMore, "Да",
                System.StringComparison.OrdinalIgnoreCase);

        /// <summary>Идентификатор последнего события — для следующей страницы.</summary>
        [JsonIgnore]
        public string NextEventId { get; set; }
    }

    /// <summary>
    /// Событие из метода СБИС.СписокИзменений.
    /// ВНИМАНИЕ: не путать с SbisEtrn.Models.DocumentEvent (событие внутри деталей документа).
    /// Помимо самого события содержит актуальные данные документа из ответа API
    /// (состояние, код перевозки, номер, дата, организация), которые заполняет
    /// SbisApiClient.ParseChanges.
    /// </summary>
    public class DocumentChangeEvent
    {
        [JsonProperty("Идентификатор")]
        public string Id { get; set; }

        [JsonIgnore]
        public string DocumentId { get; set; }

        [JsonIgnore]
        public string DocumentNumber { get; set; }

        [JsonIgnore]
        public DateTime? DocumentDate { get; set; }

        [JsonIgnore]
        public string DocumentStateCode { get; set; }

        [JsonIgnore]
        public string DocumentStateName { get; set; }

        [JsonIgnore]
        public string DocumentOrganizationKey { get; set; }

        [JsonIgnore]
        public string DocumentOrganizationFullName { get; set; }

        [JsonProperty("ДатаВремя")]
        public string DateTimeRaw { get; set; }

        [JsonProperty("Название")]
        public string Name { get; set; }

        [JsonProperty("Действие")]
        public DocumentChangeAction Action { get; set; }

        /// <summary>
        /// Коды перевозки документа (КодПеревозки на уровне документа),
        /// заполняются при разборе ответа.
        /// </summary>
        [JsonIgnore]
        public List<TransportCode> TransportCodes { get; set; } = new List<TransportCode>();
    }

    /// <summary>
    /// Действие события СБИС.СписокИзменений (поле "Действие").
    /// </summary>
    public class DocumentChangeAction
    {
        [JsonProperty("Идентификатор")]
        public string Id { get; set; }

        [JsonProperty("Название")]
        public string Name { get; set; }
    }

    public class TransportCode
    {
        [JsonProperty("Код")]
        public string Code { get; set; }

        [JsonProperty("НазваниеПерехода")]
        public string TransitionName { get; set; }

        [JsonProperty("НазваниеФазы")]
        public string PhaseName { get; set; }

        [JsonProperty("ДатаВремя")]
        public string DateTimeRaw { get; set; }
    }

    public class NavigationInfo
    {
        [JsonProperty("ЕстьЕще")]
        public string HasMore { get; set; }

        [JsonProperty("РазмерСтраницы")]
        public string PageSize { get; set; }

        [JsonProperty("Страница")]
        public string Page { get; set; }
    }
}
