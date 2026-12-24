using System;
using System.Threading.Tasks;
using SbisEtrn.Data.Repositories;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Services
{
    public class AppSettingsService
    {
        private readonly ISettingsRepository _repository;
        private AppSettingsModel _current;

        public AppSettingsService(ISettingsRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _current = new AppSettingsModel();
        }

        public AppSettingsModel Current => _current;

        public async Task LoadAsync()
        {
            _current = await _repository.LoadAsync().ConfigureAwait(false);
        }

        public async Task SaveAsync()
        {
            await _repository.SaveAsync(_current).ConfigureAwait(false);
        }

        /// <summary>
        /// Обновляет фильтры списка документов (адрес, «запомнить», «только ожидающие»).
        /// </summary>
        public async Task UpdateFiltersAsync(string address, bool remember,
            bool onlyAwaiting)
        {
            _current.DefaultDeliveryAddressFilter = address;
            _current.RememberLastFilter = remember;
            _current.OnlyAwaitingFilter = onlyAwaiting;

            await _repository.SetValueAsync("DefaultDeliveryAddressFilter", address)
                .ConfigureAwait(false);
            await _repository.SetValueAsync("RememberLastFilter", remember.ToString())
                .ConfigureAwait(false);
            await _repository.SetValueAsync("OnlyAwaitingFilter", onlyAwaiting.ToString())
                .ConfigureAwait(false);
        }

        public async Task UpdateCertificateThumbprintAsync(string thumbprint)
        {
            _current.CertificateThumbprint = thumbprint;
            await _repository.SetValueAsync(
                nameof(_current.CertificateThumbprint), thumbprint).ConfigureAwait(false);
        }

        /// <summary>
        /// Сохраняет выбранную тему оформления («Dark»/«Light»).
        /// </summary>
        public async Task SaveThemeAsync(bool dark)
        {
            _current.Theme = dark ? "Dark" : "Light";
            await _repository.SetValueAsync("Theme", _current.Theme).ConfigureAwait(false);
        }

        // ---------- Привязка текущей организации к сертификату ----------

        private const string OrganizationKeyPrefix = "OrganizationKey:";

        /// <summary>
        /// Возвращает сохранённый ключ текущей организации для сертификата
        /// (при пустом отпечатке — общий ключ по умолчанию).
        /// </summary>
        public Task<string> GetOrganizationKeyForCertificateAsync(string thumbprint)
        {
            return _repository.GetValueAsync(BuildOrganizationSettingKey(thumbprint));
        }

        /// <summary>
        /// Запоминает выбранную текущую организацию для сертификата,
        /// чтобы при следующем входе с ним открывались только её накладные.
        /// </summary>
        public Task SaveOrganizationKeyForCertificateAsync(
            string thumbprint, string organizationKey)
        {
            return _repository.SetValueAsync(
                BuildOrganizationSettingKey(thumbprint),
                organizationKey ?? string.Empty);
        }

        private static string BuildOrganizationSettingKey(string thumbprint)
        {
            var normalized = CertificateHelper.NormalizeThumbprint(thumbprint);
            if (string.IsNullOrWhiteSpace(normalized))
                normalized = "default";
            return OrganizationKeyPrefix + normalized;
        }
    }
}