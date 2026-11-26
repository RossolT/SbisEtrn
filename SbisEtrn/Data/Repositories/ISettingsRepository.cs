using System.Threading.Tasks;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Data.Repositories
{
    /// <summary>
    /// Репозиторий настроек приложения.
    /// </summary>
    public interface ISettingsRepository
    {
        /// <summary>
        /// Загрузить модель настроек из БД.
        /// </summary>
        Task<AppSettingsModel> LoadAsync();

        /// <summary>
        /// Сохранить модель настроек в БД.
        /// </summary>
        Task SaveAsync(AppSettingsModel settings);

        /// <summary>
        /// Получить значение конкретной настройки.
        /// </summary>
        Task<string> GetValueAsync(string key);

        /// <summary>
        /// Установить значение конкретной настройки.
        /// </summary>
        Task SetValueAsync(string key, string value);
    }
}