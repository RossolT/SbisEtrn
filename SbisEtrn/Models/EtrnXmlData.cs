namespace SbisEtrn.Models
{
    public class EtrnXmlData
    {
        public string DeliveryAddress { get; set; }
        public string LoadingAddress { get; set; }
        public string ShipperName { get; set; }
        public string ShipperInn { get; set; }
        public string CarrierName { get; set; }
        public string CarrierInn { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeInn { get; set; }

        // ---- Новые поля ----
        public string CargoName { get; set; }
        public decimal? GrossWeight { get; set; }
        public int? PackageCount { get; set; }
        public decimal? CargoValue { get; set; }
        public string DriverName { get; set; }
        public string DriverLicense { get; set; }
        public string VehicleBrand { get; set; }
        public string VehicleNumber { get; set; }
    }
}