using Newtonsoft.Json;

namespace SbisEtrn.Api
{
    /// <summary>
    /// Универсальный конверт JSON-RPC запроса к API СБИС.
    /// Формат соответствует примерам из документации Saby:
    /// params — объект, id — число.
    /// </summary>
    public class JsonRpcRequest
    {
        /// <summary>
        /// Версия протокола JSON-RPC. Всегда "2.0".
        /// </summary>
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; } = "2.0";

        /// <summary>
        /// Имя вызываемого метода API Saby (например, "СБИС.СписокДокументов").
        /// </summary>
        [JsonProperty("method")]
        public string Method { get; set; }

        /// <summary>
        /// Параметры вызова. Должны быть объектом (не массивом),
        /// как в примерах документации Saby.
        /// </summary>
        [JsonProperty("params")]
        public object Params { get; set; }

        /// <summary>
        /// Идентификатор запроса. Должен быть числом, как в примерах Saby.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; } = 1;
    }
}