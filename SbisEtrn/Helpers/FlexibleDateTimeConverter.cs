using System;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace SbisEtrn.Helpers
{
    /// <summary>
    /// Гибкий конвертер дат для ответов API Saby.
    /// Saby возвращает даты в форматах "dd.MM.yyyy" и "dd.MM.yyyy HH.mm.ss",
    /// а также пустые строки. Стандартный Json.NET такие даты не понимает.
    /// </summary>
    public class FlexibleDateTimeConverter : DateTimeConverterBase
    {
        private static readonly string[] Formats =
        {
            "dd.MM.yyyy HH.mm.ss",
            "dd.MM.yyyy HH:mm:ss",
            "dd.MM.yyyy",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.fff",
            "yyyy-MM-ddTHH:mm:ssZ",
            "yyyy-MM-ddTHH:mm:ss.fffZ"
        };

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime)
                || objectType == typeof(DateTime?);
        }

        public override object ReadJson(JsonReader reader, Type objectType,
            object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            if (reader.TokenType == JsonToken.Date)
                return (DateTime)reader.Value;

            if (reader.TokenType != JsonToken.String)
                return null;

            string raw = (reader.Value as string)?.Trim();

            // Пустая строка или пробелы — возвращаем null.
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            // Пытаемся распарсить по одному из известных форматов.
            if (DateTime.TryParseExact(raw, Formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                return dt;
            }

            // Запасной вариант — стандартный парсер.
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dt))
            {
                return dt;
            }

            return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dt)
                writer.WriteValue(dt.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
            else
                writer.WriteNull();
        }
    }
}