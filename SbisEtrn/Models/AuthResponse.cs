using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Ответ метода СБИС.АутентифицироватьПоСертификату.
    /// </summary>
    public class AuthResponse
    {
        /// <summary>
        /// Идентификатор сессии для последующих вызовов API.
        /// </summary>
        [JsonProperty("sessid")]
        public string SessionId { get; set; }

        /// <summary>
        /// Признак успешной аутентификации.
        /// </summary>
        [JsonIgnore]
        public bool IsSuccess => !string.IsNullOrEmpty(SessionId);
    }
}