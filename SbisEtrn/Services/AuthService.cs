using System;
using System.Threading.Tasks;
using SbisEtrn.Api;
using SbisEtrn.Infrastructure;
using SbisEtrn.Models;

namespace SbisEtrn.Services
{
    /// <summary>
    /// Управляет аутентификацией в СБИС и хранит текущую сессию.
    /// </summary>
    public class AuthService
    {
        private readonly ISbisApiClient _api;
        private readonly AppSettingsService _settings;

        public AuthService(ISbisApiClient api, AppSettingsService settings)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Идентификатор активной сессии.
        /// </summary>
        public string SessionId { get; private set; }

        /// <summary>
        /// Признак того, что сессия активна.
        /// </summary>
        public bool IsAuthenticated => !string.IsNullOrEmpty(SessionId);

        /// <summary>
        /// Аутентификация по отпечатку сертификата.
        /// </summary>
        public async Task<AuthResponse> AuthenticateAsync(string thumbprint)
        {
            if (string.IsNullOrWhiteSpace(thumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.",
                    nameof(thumbprint));

            if (!CertificateHelper.IsCertificateUsable(thumbprint, out var error))
                throw new InvalidOperationException(error);

            var response = await _api.AuthByCertAsync(thumbprint)
                .ConfigureAwait(false);

            if (response == null || !response.IsSuccess)
                throw new InvalidOperationException(
                    "СБИС не вернул идентификатор сессии.");

            SessionId = response.SessionId;
            return response;
        }

        /// <summary>
        /// Завершение текущей сессии.
        /// </summary>
        public async Task LogoutAsync()
        {
            if (string.IsNullOrEmpty(SessionId))
                return;

            try
            {
                await _api.LogoutAsync(SessionId).ConfigureAwait(false);
            }
            catch
            {
                // Игнорируем ошибки завершения сеанса.
            }
            finally
            {
                SessionId = null;
            }
        }

        /// <summary>
        /// Проверяет, что сессия установлена, иначе бросает исключение.
        /// </summary>
        public void EnsureAuthenticated()
        {
            if (!IsAuthenticated)
                throw new InvalidOperationException(
                    "Сессия не установлена. Требуется аутентификация.");
        }
    }
}