using System.Collections.Generic;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Запрос метода СБИС.ВыполнитьДействие.
    /// </summary>
    public class ActionExecuteRequest
    {
        /// <summary>Идентификатор документа.</summary>
        public string DocumentId { get; set; }

        /// <summary>Название перехода (например, "Получен полностью").</summary>
        public string Action { get; set; }

        /// <summary>Отпечаток сертификата подписи.</summary>
        public string CertificateThumbprint { get; set; }

        /// <summary>Идентификатор вложения (guid), которое подписываем.</summary>
        public string AttachmentId { get; set; }

        /// <summary>Подписанный хеш в Base64.</summary>
        public string SignatureBase64 { get; set; }

        /// <summary>Устаревшее поле — оставлено для совместимости.</summary>
        [JsonIgnore]
        public List<Signature> Signatures { get; set; } = new List<Signature>();
    }

    public class Signature
    {
        public string AttachmentId { get; set; }
        public string SignatureBase64 { get; set; }
        public string CertificateThumbprint { get; set; }
    }
}