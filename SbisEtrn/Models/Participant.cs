using Newtonsoft.Json;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Участник документооборота ЭТрН.
    /// </summary>
    public class Participant
    {
        /// <summary>
        /// Роль участника: "Грузоотправитель", "Грузополучатель", "Перевозчик".
        /// </summary>
        [JsonProperty("role")]
        public string Role { get; set; }

        /// <summary>
        /// Название организации.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// ИНН организации.
        /// </summary>
        [JsonProperty("inn")]
        public string Inn { get; set; }

        /// <summary>
        /// КПП организации.
        /// </summary>
        [JsonProperty("kpp")]
        public string Kpp { get; set; }

        /// <summary>
        /// Адрес.
        /// </summary>
        [JsonProperty("address")]
        public string Address { get; set; }

        /// <summary>
        /// Идентификатор участника в системе СБИС.
        /// </summary>
        [JsonProperty("participant_id")]
        public string ParticipantId { get; set; }
    }
}