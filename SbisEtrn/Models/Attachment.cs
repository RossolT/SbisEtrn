using System.Collections.Generic;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    public class Attachment
    {
        [JsonProperty("Идентификатор")] public string Id { get; set; }
        [JsonProperty("Название")] public string Name { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }
        [JsonProperty("Хеш")] public string Hash { get; set; }
        [JsonProperty("Размер")] public long Size { get; set; }
        [JsonProperty("Подписан")] public bool IsSigned { get; set; }

        /// <summary>Ссылка на PDF-версию вложения.</summary>
        [JsonProperty("СсылкаНаPDF")] public string LinkToPdf { get; set; }

        [JsonProperty("Файл")] public AttachmentFile File { get; set; }

        [JsonProperty("Подпись")]
        public List<AttachmentSignature> Signatures { get; set; }
            = new List<AttachmentSignature>();

        [JsonProperty("Модифицирован")] public string Modified { get; set; }
        [JsonProperty("УдаленКонтрагент")] public string DeletedByCounterparty { get; set; }
    }

    public class AttachmentFile
    {
        [JsonProperty("Имя")] public string Name { get; set; }
        [JsonProperty("Ссылка")] public string Link { get; set; }
        [JsonProperty("Хеш")] public string Hash { get; set; }
    }

    public class AttachmentSignature
    {
        [JsonProperty("Направление")] public string Direction { get; set; }
        [JsonProperty("Тип")] public string Type { get; set; }
        [JsonProperty("Сертификат")] public SignatureCertificate Certificate { get; set; }
        [JsonProperty("Файл")] public AttachmentFile File { get; set; }
    }

    public class SignatureCertificate
    {
        [JsonProperty("Алгоритм")] public string Algorithm { get; set; }
        [JsonProperty("Отпечаток")] public string Thumbprint { get; set; }
        [JsonProperty("СерийныйНомер")] public string SerialNumber { get; set; }
        [JsonProperty("ФИО")] public string FullName { get; set; }
        [JsonProperty("ИНН")] public string Inn { get; set; }
        [JsonProperty("ОГРНИП")] public string Ogrnip { get; set; }
        [JsonProperty("Издатель")] public string Issuer { get; set; }
        [JsonProperty("ДействителенС")] public System.DateTime? ValidFrom { get; set; }
        [JsonProperty("ДействителенПо")] public System.DateTime? ValidTo { get; set; }
        [JsonProperty("Квалифицированный")] public string Qualified { get; set; }

        [JsonProperty("Доверенность")]
        public List<PowerOfAttorney> PowersOfAttorney { get; set; }
            = new List<PowerOfAttorney>();
    }

    public class PowerOfAttorney
    {
        [JsonProperty("ВнутрНомер")] public string InternalNumber { get; set; }
        [JsonProperty("ИННДоверителя")] public string PrincipalInn { get; set; }
        [JsonProperty("ИННПредставителя")] public string RepresentativeInn { get; set; }
        [JsonProperty("ИдентификаторМЧД")] public string EmchdId { get; set; }
        [JsonProperty("СистемаХраненияМЧД")] public string EmchdStorage { get; set; }
        [JsonProperty("Статус")] public string Status { get; set; }
        [JsonProperty("ДействительнаС")] public System.DateTime? ValidFrom { get; set; }
        [JsonProperty("ДействительнаПо")] public System.DateTime? ValidTo { get; set; }
    }
}