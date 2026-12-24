using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SbisEtrn.Helpers
{
    /// <summary>
    /// Сокращает наименования организаций для компактного отображения
    /// в списке накладных и фильтре организаций:
    /// «Общество с ограниченной ответственностью "Ромашка"» → «ООО «Ромашка»».
    /// Полные наименования при этом не меняются — они остаются в базе,
    /// в деталях документа и подсказках.
    /// </summary>
    public static class ShortNameFormatter
    {
        private static readonly Regex Spaces = new Regex(@"\s+", RegexOptions.Compiled);
        private static readonly Regex Quoted = new Regex("\"([^\"]+)\"", RegexOptions.Compiled);

        private static readonly KeyValuePair<Regex, string>[] Rules = BuildRules();

        private static KeyValuePair<Regex, string>[] BuildRules()
        {
            var pairs = new[]
            {
                new[] { @"федеральное\s+государственное\s+унитарное\s+предприятие", "ФГУП" },
                new[] { @"федерального\s+государственного\s+унитарного\s+предприятия", "ФГУП" },
                new[] { @"государственное\s+унитарное\s+предприятие", "ГУП" },
                new[] { @"государственного\s+унитарного\s+предприятия", "ГУП" },
                new[] { @"муниципальное\s+унитарное\s+предприятие", "МУП" },
                new[] { @"муниципального\s+унитарного\s+предприятия", "МУП" },

                new[] { @"публичное\s+акционерное\s+общество", "ПАО" },
                new[] { @"публичного\s+акционерного\s+общества", "ПАО" },
                new[] { @"непубличное\s+акционерное\s+общество", "НАО" },
                new[] { @"непубличного\s+акционерного\s+общества", "НАО" },
                new[] { @"закрытое\s+акционерное\s+общество", "ЗАО" },
                new[] { @"закрытого\s+акционерного\s+общества", "ЗАО" },
                new[] { @"открытое\s+акционерное\s+общество", "ОАО" },
                new[] { @"открытого\s+акционерного\s+общества", "ОАО" },
                new[] { @"акционерное\s+общество", "АО" },
                new[] { @"акционерного\s+общества", "АО" },

                new[] { @"общество\s+с\s+ограниченной\s+ответственностью", "ООО" },
                new[] { @"общества\s+с\s+ограниченной\s+ответственностью", "ООО" },
                new[] { @"обществу\s+с\s+ограниченной\s+ответственностью", "ООО" },
                new[] { @"общество\s+с\s+дополнительной\s+ответственностью", "ОДО" },
                new[] { @"общества\s+с\s+дополнительной\s+ответственностью", "ОДО" },

                new[] { @"индивидуальный\s+предприниматель", "ИП" },
                new[] { @"индивидуального\s+предпринимателя", "ИП" },
                new[] { @"автономная\s+некоммерческая\s+организация", "АНО" },
                new[] { @"автономной\s+некоммерческой\s+организации", "АНО" },
                new[] { @"сельскохозяйственный\s+производственный\s+кооператив", "СПК" },
                new[] { @"производственный\s+кооператив", "ПК" }
            };

            var result = new KeyValuePair<Regex, string>[pairs.Length];
            for (int i = 0; i < pairs.Length; i++)
            {
                result[i] = new KeyValuePair<Regex, string>(
                    new Regex(pairs[i][0], RegexOptions.IgnoreCase | RegexOptions.Compiled),
                    pairs[i][1]);
            }
            return result;
        }

        /// <summary>
        /// Возвращает сокращённое наименование организации. Если сокращение
        /// не удалось (или оно не короче исходного), возвращает исходное.
        /// </summary>
        public static string Shorten(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return name;

            string original = name.Trim();
            string result = Spaces.Replace(original, " ");

            foreach (var rule in Rules)
                result = rule.Key.Replace(result, rule.Value);

            // Прямые кавычки → «ёлочки».
            result = Quoted.Replace(result, "«$1»");
            result = Spaces.Replace(result, " ").Trim();

            return result.Length < original.Length ? result : original;
        }
    }
}
