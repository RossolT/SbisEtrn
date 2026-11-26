using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Ответ методов, возвращающих список документов.
    /// </summary>
    public class DocumentListResponse
    {
        /// <summary>
        /// Список документов.
        /// </summary>
        [JsonIgnore]
        public List<Document> Documents { get; set; } = new List<Document>();

        /// <summary>
        /// Общее количество документов в выборке.
        /// </summary>
        [JsonIgnore]
        public int TotalCount { get; set; }

        /// <summary>
        /// Признак того, что есть ещё страницы.
        /// </summary>
        [JsonIgnore]
        public bool HasMore { get; set; }

        /// <summary>
        /// Курсор для запроса следующей страницы
        /// (объект "Навигация.СледующаяПозиция" из ответа СБИС).
        /// </summary>
        [JsonIgnore]
        public JToken NextPosition { get; set; }
    }
}