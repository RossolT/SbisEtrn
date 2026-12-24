namespace SbisEtrn.Infrastructure
{
    public class AppSettingsModel
    {
        public string CertificateThumbprint { get; set; }
        public string SbisApiUrl { get; set; } = "https://online.sbis.ru/service/?srv=1";
        public int TimeoutSeconds { get; set; } = 30;
        public string DefaultDeliveryAddressFilter { get; set; }
        public bool RememberLastFilter { get; set; } = true;
        public bool OnlyAwaitingFilter { get; set; } = false;
        public int DefaultPeriodDays { get; set; } = 7;
        public string CertificateContainerName { get; set; }
        public string Theme { get; set; } = "Dark";

        public AppSettingsModel Clone()
        {
            return new AppSettingsModel
            {
                CertificateThumbprint = CertificateThumbprint,
                SbisApiUrl = SbisApiUrl,
                TimeoutSeconds = TimeoutSeconds,
                DefaultDeliveryAddressFilter = DefaultDeliveryAddressFilter,
                RememberLastFilter = RememberLastFilter,
                OnlyAwaitingFilter = OnlyAwaitingFilter,
                DefaultPeriodDays = DefaultPeriodDays,
                CertificateContainerName = CertificateContainerName,
                Theme = Theme
            };
        }
    }
}