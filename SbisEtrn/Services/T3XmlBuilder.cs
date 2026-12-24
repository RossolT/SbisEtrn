using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SbisEtrn.Services
{
    public static class T3XmlBuilder
    {
        // Названия действий в API СБИС (поле "Название" в СБИС.ПодготовитьДействие).
        // Для полной приёмки сервер ожидает именно "Получен", а не UI-подпись.
        public const string ActionFull = "Получен";
        public const string ActionPartial = "Получен частично";

        // Текст для интерфейса (радиокнопки в диалоге выбора действия).
        public const string ActionFullDisplay = "Получен полностью";
        public const string ActionPartialDisplay = "Получен частично";

        public static string GetActionDisplayName(string action)
        {
            return action == ActionFull ? ActionFullDisplay : action;
        }

        private const string SoderzhOperFull =
            "Лицом, управомоченным на получение груза, при указанных обстоятельствах " +
            "принят от перевозчика груз с указанными характеристиками";

        private const string SoderzhOperPart =
            "Лицом, управомоченным на получение груза, при указанных обстоятельствах " +
            "принята часть груза с указанными характеристиками";

        public class AcceptanceData
        {
            public string Action { get; set; }
            public DateTime ArrivalDateTime { get; set; }
            public DateTime DepartureDateTime { get; set; }
            public DateTime AcceptanceDateTime { get; set; }
            public int AcceptedPackages { get; set; }
            public decimal AcceptedGrossWeight { get; set; }
            public string StateComment { get; set; }
            public string SignerLastName { get; set; }
            public string SignerFirstName { get; set; }
            public string SignerMiddleName { get; set; }
        }

        public static byte[] BuildBytes(T1Data t1, AcceptanceData data,
            string consigneeFullName)
        {
            string soderzhOper = MapActionToSoderzhOper(data.Action);
            string dateInf = data.AcceptanceDateTime.ToString("dd.MM.yyyy");
            string timeInf = data.AcceptanceDateTime.ToString("HH:mm:ss");
            string dateTimeFmt = "dd.MM.yyyyTHH:mm:sszzz";

            if (data.AcceptedPackages <= 0 || data.AcceptedGrossWeight <= 0m)
            {
                throw new InvalidOperationException(
                    $"Данные приёмки не заполнены: " +
                    $"мест={data.AcceptedPackages}, " +
                    $"вес брутто={data.AcceptedGrossWeight}.");
            }

            var doc = new XDocument(
                new XDeclaration("1.0", "windows-1251", null),
                new XElement("Файл",
                    new XAttribute("ВерсПрог", "SbisEtrn 1.0"),
                    new XAttribute("ВерсФорм", "5.01"),
                    new XAttribute("ИдФайл",
                        "ON_TRNACLGRPO_" + Guid.NewGuid().ToString("N").ToUpper()),

                    new XElement("Документ",
                        new XAttribute("ВрИнфГП", timeInf),
                        new XAttribute("ДатИнфГП", dateInf),
                        new XAttribute("КНД", "1110341"),
                        new XAttribute("НаимЭконСубСост",
                            consigneeFullName ?? string.Empty),
                        new XAttribute("ПоФактХЖ",
                            "Транспортная накладная, информация грузополучателя о приеме груза"),

                        new XElement("СодИнфГП",
                            new XAttribute("СодОпПр", soderzhOper),

                            new XElement("ПриемГрузГП",
                                new XAttribute("ЗаявДатВрПриб",
                                    data.ArrivalDateTime.ToString(dateTimeFmt)),
                                new XAttribute("КолМестПриемЧ",
                                    data.AcceptedPackages.ToString(
                                        CultureInfo.InvariantCulture)),
                                new XAttribute("МасБрутЗначПрием",
                                    FormatDecimal(data.AcceptedGrossWeight)),
                                new XAttribute("МетОпрМасс", "01"),
                                new XAttribute("НалКоорТочВрЗПр", "1"),
                                new XAttribute("НалКоорТочВрФПр", "1"),
                                new XAttribute("НалКоорТочВрФУб", "1"),
                                new XAttribute("ОбщСвСост",
                                    string.IsNullOrWhiteSpace(data.StateComment)
                                        ? "ОК"
                                        : data.StateComment),
                                new XAttribute("ФДатВрПриб",
                                    data.ArrivalDateTime.ToString(dateTimeFmt)),
                                new XAttribute("ФДатВрУбыт",
                                    data.DepartureDateTime.ToString(dateTimeFmt)),

                                new XElement("АдрВыгруз",
                                    new XElement("АдресИнф",
                                        new XAttribute("АдрТекст",
                                            t1?.UnloadingAddress ?? string.Empty),
                                        new XAttribute("КодСтр", "643")))
                            )
                        ),

                        new XElement("Подписант",
                            new XAttribute("Должн", "Физическое лицо"),
                            new XAttribute("СтатПодп", "1"),
                            new XElement("ФИО",
                                new XAttribute("Имя",
                                    data.SignerFirstName ?? string.Empty),
                                new XAttribute("Отчество",
                                    data.SignerMiddleName ?? string.Empty),
                                new XAttribute("Фамилия",
                                    data.SignerLastName ?? string.Empty)))
                    )
                )
            );

            var settings = new XmlWriterSettings
            {
                Encoding = Encoding.GetEncoding(1251),
                Indent = true,
                OmitXmlDeclaration = false
            };

            using (var ms = new MemoryStream())
            {
                using (var xw = XmlWriter.Create(ms, settings))
                {
                    doc.Save(xw);
                }

                byte[] bytes = ms.ToArray();

                if (bytes.Length < 300)
                {
                    throw new InvalidOperationException(
                        $"XML Т3 сформировался подозрительно коротким: " +
                        $"{bytes.Length} байт.");
                }

                return bytes;
            }
        }

        private static string FormatDecimal(decimal value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string MapActionToSoderzhOper(string action)
        {
            switch (action)
            {
                case ActionPartial: return SoderzhOperPart;
                case ActionFull:
                default: return SoderzhOperFull;
            }
        }
    }

    public class T1Data
    {
        public string UidTrn { get; set; }
        public string NumberTrn { get; set; }
        public DateTime DateTrn { get; set; }
        public string UnloadingAddress { get; set; }
        public int PackageCount { get; set; }
        public decimal GrossWeight { get; set; }
    }
}