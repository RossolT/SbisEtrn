namespace SbisEtrn.Api
{
    public class SbisApiSettings
    {
        public string AuthUrl { get; set; } = "https://online.sbis.ru/auth/service/";

        /// <summary>Базовый URL для общих методов API Saby.</summary>
        public string BaseUrl { get; set; } = "https://online.sbis.ru/service/?srv=1";

        /// <summary>
        /// URL ЭТрН API (методы СБИС.ПодготовитьДействие, СБИС.ВыполнитьДействие,
        /// СБИС.ЗаписатьДокумент, СБИС.ЗаписатьВложение и т.п.).
        /// </summary>
        public string EtrnUrl { get; set; } = "https://tms.saby.ru/service/";

        public int TimeoutSeconds { get; set; } = 30;

        public string AuthMethodName { get; set; } = "СБИС.АутентифицироватьПоСертификату";
        public string ListDocumentsByEventsMethodName { get; set; } = "СБИС.СписокДокументовПоСобытиям";
        public string ReadDocumentMethodName { get; set; } = "СБИС.ПрочитатьДокумент";
        public string PrepareActionMethodName { get; set; } = "СБИС.ПодготовитьДействие";
        public string ExecuteActionMethodName { get; set; } = "СБИС.ВыполнитьДействие";
        public string ListChangesMethodName { get; set; } = "СБИС.СписокИзменений";
        public string LogoutMethodName { get; set; } = "СБИС.ЗавершитьСеанс";
    }
}