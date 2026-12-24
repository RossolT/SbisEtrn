using System;
using System.Data.SQLite;
using System.Globalization;
using System.Threading.Tasks;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Data.Repositories
{
    public class SettingsRepository : ISettingsRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        private const string KeyCertThumbprint = "CertificateThumbprint";
        private const string KeySbisApiUrl = "SbisApiUrl";
        private const string KeyTimeoutSeconds = "TimeoutSeconds";
        private const string KeyDeliveryAddressFilter = "DefaultDeliveryAddressFilter";
        private const string KeyRememberLastFilter = "RememberLastFilter";
        private const string KeyOnlyAwaitingFilter = "OnlyAwaitingFilter";
        private const string KeyDefaultPeriodDays = "DefaultPeriodDays";
        private const string KeyCertificateContainerName = "CertificateContainerName";
        private const string KeyTheme = "Theme";

        private readonly SbisEtrnDbContext _context;

        public SettingsRepository(SbisEtrnDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<AppSettingsModel> LoadAsync()
        {
            var model = new AppSettingsModel();

            model.CertificateThumbprint = await GetValueAsync(KeyCertThumbprint);
            model.SbisApiUrl = await GetValueAsync(KeySbisApiUrl) ?? model.SbisApiUrl;
            model.DefaultDeliveryAddressFilter = await GetValueAsync(KeyDeliveryAddressFilter);
            model.CertificateContainerName = await GetValueAsync(KeyCertificateContainerName);
            model.Theme = await GetValueAsync(KeyTheme) ?? model.Theme;

            var timeout = await GetValueAsync(KeyTimeoutSeconds);
            if (int.TryParse(timeout, NumberStyles.Integer, CultureInfo.InvariantCulture, out var t))
                model.TimeoutSeconds = t;

            var remember = await GetValueAsync(KeyRememberLastFilter);
            if (bool.TryParse(remember, out var r))
                model.RememberLastFilter = r;

            var onlyAwaiting = await GetValueAsync(KeyOnlyAwaitingFilter);
            if (bool.TryParse(onlyAwaiting, out var oa))
                model.OnlyAwaitingFilter = oa;

            var period = await GetValueAsync(KeyDefaultPeriodDays);
            if (int.TryParse(period, NumberStyles.Integer, CultureInfo.InvariantCulture, out var p))
                model.DefaultPeriodDays = p;

            return model;
        }

        public async Task SaveAsync(AppSettingsModel settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            await SetValueAsync(KeyCertThumbprint, settings.CertificateThumbprint);
            await SetValueAsync(KeySbisApiUrl, settings.SbisApiUrl);
            await SetValueAsync(KeyTimeoutSeconds,
                settings.TimeoutSeconds.ToString(CultureInfo.InvariantCulture));
            await SetValueAsync(KeyDeliveryAddressFilter, settings.DefaultDeliveryAddressFilter);
            await SetValueAsync(KeyRememberLastFilter, settings.RememberLastFilter.ToString());
            await SetValueAsync(KeyOnlyAwaitingFilter, settings.OnlyAwaitingFilter.ToString());
            await SetValueAsync(KeyDefaultPeriodDays,
                settings.DefaultPeriodDays.ToString(CultureInfo.InvariantCulture));
            await SetValueAsync(KeyCertificateContainerName, settings.CertificateContainerName);
            await SetValueAsync(KeyTheme, settings.Theme);
        }

        public Task<string> GetValueAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Не указан ключ настройки.", nameof(key));

            return _context.ExecuteAsync(conn =>
            {
                const string sql = "SELECT Value FROM Settings WHERE Key = @key";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@key", key);
                    var result = cmd.ExecuteScalar();
                    return result == null || result == DBNull.Value
                        ? null
                        : Convert.ToString(result, CultureInfo.InvariantCulture);
                }
            });
        }

        public Task SetValueAsync(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Не указан ключ настройки.", nameof(key));

            return _context.ExecuteAsync(conn =>
            {
                const string sql = @"
INSERT INTO Settings (Key, Value, UpdatedUtc)
VALUES (@key, @value, @updated)
ON CONFLICT(Key) DO UPDATE SET
    Value      = excluded.Value,
    UpdatedUtc = excluded.UpdatedUtc;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@key", key);
                    cmd.Parameters.AddWithValue("@value", (object)value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@updated",
                        DateTime.UtcNow.ToString(DateFormat, CultureInfo.InvariantCulture));

                    cmd.ExecuteNonQuery();
                }
            });
        }
    }
}
