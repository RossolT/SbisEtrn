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
    }
}