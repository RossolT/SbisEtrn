using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using SbisEtrn.Models;

namespace SbisEtrn.Api
{
    public static class SbisApiClientParser
    {
        public static EtrnXmlData Parse(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) return null;

            try
            {
                var doc = XDocument.Parse(xml);
                var r = new EtrnXmlData
                {
                    DeliveryAddress = ExtractAddress(doc, "АдресДостГр"),
                    LoadingAddress = ExtractAddress(doc, "ФАдресПогр")
                };

                // Грузоотправитель
                var sg = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "РекИдентГО");
                if (sg != null)
                {
                    var el = sg.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвЮЛУч");
                    if (el != null)
                    {
                        r.ShipperName = (string)el.Attribute("НаимОрг")
                            ?? (string)el.Attribute("НаимОргСокр");
                        r.ShipperInn = (string)el.Attribute("ИННЮЛ");
                    }
                }

                // Перевозчик
                var per = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвПер");
                if (per != null)
                {
                    var ul = per.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвЮЛУч");
                    var ip = per.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвИП");
                    if (ul != null)
                    {
                        r.CarrierName = (string)ul.Attribute("НаимОрг");
                        r.CarrierInn = (string)ul.Attribute("ИННЮЛ");
                    }
                    else if (ip != null)
                    {
                        r.CarrierInn = (string)ip.Attribute("ИННФЛ");
                        var fio = ip.Descendants().FirstOrDefault(e => e.Name.LocalName == "ФИО");
                        if (fio != null)
                        {
                            string fam = (string)fio.Attribute("Фамилия");
                            string nam = (string)fio.Attribute("Имя");
                            string ot = (string)fio.Attribute("Отчество");
                            r.CarrierName = $"ИП {fam} {nam} {ot}".Trim();
                        }
                    }
                }

                // Грузополучатель
                var gp = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "РекИдентГП");
                if (gp != null)
                {
                    var el = gp.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвЮЛУч");
                    if (el != null)
                    {
                        r.ConsigneeName = (string)el.Attribute("НаимОрг");
                        r.ConsigneeInn = (string)el.Attribute("ИННЮЛ");
                    }
                }

                // ---- Груз ----
                var opGruz = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "ОпГруз");
                if (opGruz != null)
                {
                    r.CargoName = (string)opGruz.Attribute("НаимГруз");

                    // В реальном Т1 вес брутто находится во вложенном ПлМасГруз
                    // (Атрибут МасБрутЗнач), но поддерживаем и вариант на ОпГруз.
                    string grossRaw = (string)opGruz.Attribute("МасБрутЗнач");
                    if (string.IsNullOrWhiteSpace(grossRaw))
                    {
                        var plMass = opGruz.Descendants()
                                           .FirstOrDefault(e => e.Name.LocalName == "ПлМасГруз")
                                     ?? doc.Descendants()
                                           .FirstOrDefault(e => e.Name.LocalName == "ПлМасГруз");
                        grossRaw = (string)plMass?.Attribute("МасБрутЗнач");
                    }

                    if (TryParseDecimal(grossRaw, out var gw))
                        r.GrossWeight = gw;

                    string count = (string)opGruz.Attribute("КолМестГр");
                    if (!string.IsNullOrWhiteSpace(count) &&
                        int.TryParse(count, out var pc))
                        r.PackageCount = pc;
                }

                // ---- Стоимость груза ----
                var cennGruz = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "ЦеннГруз");
                if (cennGruz != null &&
                    TryParseDecimal((string)cennGruz.Attribute("СтЦеннГр"), out var cv))
                {
                    r.CargoValue = cv;
                }

                // ---- Водитель ----
                var vod = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "СвВодит");
                if (vod != null)
                {
                    var fio = vod.Descendants().FirstOrDefault(e => e.Name.LocalName == "ФИО");
                    if (fio != null)
                    {
                        string fam = (string)fio.Attribute("Фамилия");
                        string nam = (string)fio.Attribute("Имя");
                        string ot = (string)fio.Attribute("Отчество");
                        r.DriverName = $"{fam} {nam} {ot}".Trim();
                    }
                    r.DriverLicense = (string)vod.Attribute("НомВУ");
                }

                // ---- ТС ----
                var ts = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "ТС");
                if (ts != null)
                {
                    r.VehicleNumber = (string)ts.Attribute("РегНомер");
                    var parTs = ts.Descendants().FirstOrDefault(e => e.Name.LocalName == "ПарТС");
                    if (parTs != null)
                        r.VehicleBrand = (string)parTs.Attribute("Марка");
                }

                return r;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string ExtractAddress(XDocument doc, string nodeName)
        {
            if (doc == null) return null;

            var node = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == nodeName);
            if (node == null) return null;

            var inf = node.Descendants().FirstOrDefault(e => e.Name.LocalName == "АдресИнф");
            if (inf != null)
            {
                var txt = (string)inf.Attribute("АдрТекст");
                if (!string.IsNullOrWhiteSpace(txt)) return txt.Trim();
            }

            var rf = node.Descendants().FirstOrDefault(e => e.Name.LocalName == "АдресРФ");
            if (rf != null) return BuildAddressFromAdresRf(rf);

            return null;
        }

        /// <summary>
        /// Разбирает десятичное число из XML-атрибута (точка/запятая, пробелы-разделители).
        /// </summary>
        public static bool TryParseDecimal(string raw, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            // Убираем пробелы-разделители разрядов (в т.ч. неразрывные).
            var s = raw.Trim()
                .Replace(" ", string.Empty)
                .Replace("\u00A0", string.Empty)
                .Replace("\u202F", string.Empty);

            int comma = s.LastIndexOf(',');
            int dot = s.LastIndexOf('.');

            if (comma >= 0 && dot >= 0)
            {
                // Десятичный разделитель — тот, что правее; второй убираем как групповой.
                if (comma > dot)
                    s = s.Replace(".", string.Empty).Replace(',', '.');
                else
                    s = s.Replace(",", string.Empty);
            }
            else if (comma >= 0)
            {
                // Запятая без точки — десятичный разделитель.
                s = s.Replace(',', '.');
            }

            return decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static string BuildAddressFromAdresRf(XElement rf)
        {
            var parts = new List<string>(8);

            void Add(string name, string prefix = null)
            {
                var v = ((string)rf.Attribute(name))?.Trim();
                if (!string.IsNullOrWhiteSpace(v))
                    parts.Add(prefix == null ? v : $"{prefix} {v}");
            }

            Add("Индекс");
            Add("НаимРегион");
            Add("Район");
            Add("Город", "г.");
            Add("НаселПункт");
            Add("Улица", "ул.");
            Add("Дом", "д.");
            Add("Корпус", "корп.");
            Add("Стр", "стр.");
            Add("Кварт", "кв.");

            return parts.Count == 0 ? null : string.Join(", ", parts);
        }
    }
}