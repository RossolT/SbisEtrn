using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Ответ метода СБИС.ПодготовитьДействие.
    /// Структура ответа:
    /// {
    ///   "Идентификатор": "...",
    ///   "Этап": [
    ///     {
    ///       "Вложение": [
    ///         {
    ///           "Идентификатор": "...",
    ///           "ТребуемоеДействие": "Подписать",
    ///           "Файл": { "Имя": "...", "Ссылка": "...", "Хеш": "..." }
    ///         }
    ///       ],
    ///       "Действие": [ { "Название": "...", "ТребуетПодписания": "Да" } ]
    ///     }
    ///   ]
    /// }
    /// </summary>
    public class ActionPrepareResponse
    {
        [JsonProperty("Идентификатор")]
        public string DocumentId { get; set; }

        [JsonProperty("Этап")]
        public List<PrepareStage> Stages { get; set; } = new List<PrepareStage>();

        /// <summary>
        /// Плоский список вложений из всех этапов — то, что нужно подписать.
        /// </summary>
        [JsonIgnore]
        public List<PrepareAttachment> AttachmentsToSign
        {
            get
            {
                var result = new List<PrepareAttachment>();
                if (Stages == null) return result;

                foreach (var stage in Stages)
                {
                    if (stage?.Attachments == null) continue;

                    foreach (var att in stage.Attachments)
                    {
                        if (att == null) continue;

                        // Определяем, требует ли вложение подписи.
                        // Приоритет:
                        //   1) ТребуемоеДействие = "Подписать"
                        //   2) Хеш непустой
                        bool requires =
                            string.Equals(att.RequiredAction, "Подписать",
                                StringComparison.OrdinalIgnoreCase)
                            || !string.IsNullOrWhiteSpace(att.Hash);

                        att.RequiresSignature = requires;
                        result.Add(att);
                    }
                }

                return result;
            }
        }
    }

    /// <summary>
    /// Один этап из ответа ПодготовитьДействие.
    /// </summary>
    public class PrepareStage
    {
        [JsonProperty("Вложение")]
        public List<PrepareAttachment> Attachments { get; set; } = new List<PrepareAttachment>();

        [JsonProperty("Действие")]
        public List<PrepareActionInfo> Actions { get; set; } = new List<PrepareActionInfo>();

        /// <summary>
        /// Правда ли, что действие требует подписи (по первому действию этапа).
        /// </summary>
        [JsonIgnore]
        public bool RequiresSignature =>
            Actions != null && Actions.Any(a =>
                string.Equals(a.RequiresSignature, "Да",
                    StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Вложение, которое требуется подписать.
    /// Хеш и ссылка лежат внутри вложенного объекта "Файл".
    /// </summary>
    public class PrepareAttachment
    {
        [JsonProperty("Идентификатор")]
        public string Id { get; set; }

        [JsonProperty("Файл")]
        public PrepareFile File { get; set; }

        [JsonProperty("ТребуемоеДействие")]
        public string RequiredAction { get; set; }

        [JsonIgnore]
        public string Hash => File?.Hash;

        [JsonIgnore]
        public string Link => File?.Link;

        [JsonIgnore]
        public string Name => File?.Name;

        /// <summary>Заполняется при разборе ответа.</summary>
        [JsonIgnore]
        public bool RequiresSignature { get; set; }
    }

    /// <summary>
    /// Файл вложения: имя, ссылка, хеш.
    /// </summary>
    public class PrepareFile
    {
        [JsonProperty("Имя")]
        public string Name { get; set; }

        [JsonProperty("Ссылка")]
        public string Link { get; set; }

        [JsonProperty("Хеш")]
        public string Hash { get; set; }
    }

    /// <summary>
    /// Действие внутри этапа.
    /// </summary>
    public class PrepareActionInfo
    {
        [JsonProperty("Название")]
        public string Name { get; set; }

        [JsonProperty("ТребуетПодписания")]
        public string RequiresSignature { get; set; }

        [JsonProperty("ТребуетКомментария")]
        public string RequiresComment { get; set; }

        [JsonProperty("ТипПодписи")]
        public string SignatureType { get; set; }
    }
}