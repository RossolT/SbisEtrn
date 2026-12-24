using System;

namespace SbisEtrn.Data.Entities
{
    public class DocumentEntity
    {
        public string Id { get; set; }
        public string Number { get; set; }
        public DateTime DocumentDate { get; set; }
        public string Status { get; set; }
        public int StateCode { get; set; }

        public string Contractor { get; set; }
        public string ContractorInn { get; set; }
        public string DeliveryAddress { get; set; }
        public string Direction { get; set; }

        public string LoadingAddress { get; set; }
        public string ShipperName { get; set; }
        public string ShipperInn { get; set; }
        public string CarrierName { get; set; }
        public string CarrierInn { get; set; }
        public string Kind { get; set; }

        public int? PackageCount { get; set; }
        public decimal? GrossWeight { get; set; }
        public string CargoName { get; set; }

        public string OurOrganizationFullName { get; set; }

        /// <summary>
        /// Ключ нашей организации (ИНН или полное наименование) для фильтрации
        /// документов текущей организации в общем локальном кэше.
        /// </summary>
        public string OurOrganizationKey { get; set; }

        public string PdfLink { get; set; }

        /// <summary>
        /// Ссылка на карточку документа в Saby (СсылкаДляНашаОрганизация).
        /// Используется для встроенного просмотра в WebView2.
        /// </summary>
        public string DocumentUrl { get; set; }

        public string TransportCode { get; set; }
        public string TransportPhase { get; set; }
        public string TransportTransition { get; set; }

        public DateTime? XmlCachedUtc { get; set; }
        public DateTime LastSyncUtc { get; set; }
    }
}