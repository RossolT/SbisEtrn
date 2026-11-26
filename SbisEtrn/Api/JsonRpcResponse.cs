using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SbisEtrn.Api
{
    public class JsonRpcResponse
    {
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("result")]
        public JToken Result { get; set; }

        [JsonProperty("error")]
        public JsonRpcError Error { get; set; }

        [JsonIgnore]
        public bool IsSuccess => Error == null;
    }

    public class JsonRpcError
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public JToken Data { get; set; }

        public override string ToString()
            => $"Ошибка API СБИС [{Code}]: {Message}";
    }
}