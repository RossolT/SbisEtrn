using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SbisEtrn.Helpers
{
    /// <summary>
    /// Методы-расширения для часто используемых операций со строками,
    /// датами и коллекциями.
    /// </summary>
    public static class Extensions
    {
        // ---------- Строки ----------

        /// <summary>
        /// Безопасный Trim: возвращает пустую строку, если значение null.
        /// </summary>
        public static string SafeTrim(this string value)
            => value?.Trim() ?? string.Empty;

        /// <summary>
        /// Проверяет, что строка null или состоит только из пробелов.
        /// </summary>
        public static bool IsNullOrWhiteSpace(this string value)
            => string.IsNullOrWhiteSpace(value);

        /// <summary>
        /// Проверяет, что строка не null и не пуста.
        /// </summary>
        public static bool IsNotNullOrWhiteSpace(this string value)
            => !string.IsNullOrWhiteSpace(value);

        /// <summary>
        /// Обрезает строку до указанной длины, добавляя многоточие при необходимости.
        /// </summary>
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            if (maxLength <= 0)
                return string.Empty;

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength) + "…";
        }

        /// <summary>
        /// Сравнивает две строки без учёта регистра и пробелов.
        /// </summary>
        public static bool EqualsIgnoreCase(this string value, string other)
            => string.Equals(value?.Trim(), other?.Trim(),
                StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Содержит ли строка подстроку без учёта регистра.
        /// </summary>
        public static bool ContainsIgnoreCase(this string value, string substring)
        {
            if (value == null || substring == null)
                return false;

            return value.IndexOf(substring, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Приводит строку к Title Case (первая буква — заглавная).
        /// </summary>
        public static string ToTitleCase(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLower());
        }

        // ---------- Даты ----------

        /// <summary>
        /// Форматирует DateTime по указанному шаблону.
        /// </summary>
        public static string ToFormattedString(
            this DateTime value, string format = "dd.MM.yyyy")
            => value.ToString(format, CultureInfo.InvariantCulture);

        /// <summary>
        /// Форматирует DateTime? — при отсутствии значения возвращает пустую строку.
        /// </summary>
        public static string ToFormattedString(
            this DateTime? value, string format = "dd.MM.yyyy")
            => value.HasValue
                ? value.Value.ToString(format, CultureInfo.InvariantCulture)
                : string.Empty;

        /// <summary>
        /// Возвращает первый день месяца для указанной даты.
        /// </summary>
        public static DateTime FirstDayOfMonth(this DateTime value)
            => new DateTime(value.Year, value.Month, 1);

        /// <summary>
        /// Возвращает последний день месяца для указанной даты.
        /// </summary>
        public static DateTime LastDayOfMonth(this DateTime value)
            => new DateTime(value.Year, value.Month,
                DateTime.DaysInMonth(value.Year, value.Month));

        /// <summary>
        /// Возвращает дату, отстоящую от указанной на N дней назад (без времени).
        /// </summary>
        public static DateTime DaysAgo(this DateTime value, int days)
            => value.Date.AddDays(-days);

        /// <summary>
        /// Возвращает дату, отстоящую от указанной на N дней вперёд (без времени).
        /// </summary>
        public static DateTime DaysAhead(this DateTime value, int days)
            => value.Date.AddDays(days);

        /// <summary>
        /// Округляет DateTime до начала дня (00:00:00).
        /// </summary>
        public static DateTime StartOfDay(this DateTime value)
            => value.Date;

        /// <summary>
        /// Округляет DateTime до конца дня (23:59:59).
        /// </summary>
        public static DateTime EndOfDay(this DateTime value)
            => value.Date.AddDays(1).AddSeconds(-1);

        /// <summary>
        /// Проверяет, что дата находится в указанном диапазоне (включительно).
        /// </summary>
        public static bool IsBetween(this DateTime value, DateTime from, DateTime to)
            => value >= from && value <= to;

        // ---------- Коллекции ----------

        /// <summary>
        /// Проверяет, что коллекция null или пуста.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
            => source == null || !source.Any();

        /// <summary>
        /// Проверяет, что коллекция не null и содержит хотя бы один элемент.
        /// </summary>
        public static bool IsNotNullOrEmpty<T>(this IEnumerable<T> source)
            => source != null && source.Any();

        /// <summary>
        /// Разбивает коллекцию на страницы указанного размера.
        /// </summary>
        public static IEnumerable<IEnumerable<T>> Batch<T>(
            this IEnumerable<T> source, int batchSize)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (batchSize <= 0) throw new ArgumentOutOfRangeException(nameof(batchSize));

            var bucket = new List<T>(batchSize);
            foreach (var item in source)
            {
                bucket.Add(item);
                if (bucket.Count == batchSize)
                {
                    yield return bucket;
                    bucket = new List<T>(batchSize);
                }
            }

            if (bucket.Count > 0)
                yield return bucket;
        }

        // ---------- Преобразования ----------

        /// <summary>
        /// Парсит строку в int? — возвращает null, если разбор не удался.
        /// </summary>
        public static int? ToNullableInt(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return int.TryParse(value, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var result)
                ? result
                : (int?)null;
        }

        /// <summary>
        /// Парсит строку в bool? — возвращает null, если разбор не удался.
        /// </summary>
        public static bool? ToNullableBool(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return bool.TryParse(value, out var result)
                ? result
                : (bool?)null;
        }

        /// <summary>
        /// Преобразует строку в Base64-массив байт.
        /// </summary>
        public static byte[] FromBase64(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return Array.Empty<byte>();

            return Convert.FromBase64String(value);
        }

        /// <summary>
        /// Преобразует массив байт в строку Base64.
        /// </summary>
        public static string ToBase64(this byte[] value)
        {
            if (value == null || value.Length == 0)
                return string.Empty;

            return Convert.ToBase64String(value);
        }

        /// <summary>
        /// Преобразует строку в Base64 с использованием UTF-8.
        /// </summary>
        public static string ToBase64Utf8(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// Декодирует строку Base64 в текст UTF-8.
        /// </summary>
        public static string FromBase64Utf8(this string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return string.Empty;

            return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
        }

        // ---------- Отпечатки сертификатов ----------

        /// <summary>
        /// Приводит отпечаток сертификата к единому виду:
        /// верхний регистр, без пробелов, двоеточий и дефисов.
        /// </summary>
        public static string NormalizeThumbprint(this string thumbprint)
        {
            if (string.IsNullOrWhiteSpace(thumbprint))
                return string.Empty;

            return thumbprint
                .Replace(" ", string.Empty)
                .Replace(":", string.Empty)
                .Replace("-", string.Empty)
                .ToUpperInvariant();
        }

        /// <summary>
        /// Форматирует отпечаток сертификата для отображения:
        /// разбивает на пары символов через двоеточие.
        /// </summary>
        public static string FormatThumbprint(this string thumbprint)
        {
            var normalized = thumbprint.NormalizeThumbprint();
            if (normalized.Length == 0)
                return string.Empty;

            var sb = new StringBuilder(normalized.Length + normalized.Length / 2);
            for (int i = 0; i < normalized.Length; i += 2)
            {
                if (i > 0) sb.Append(':');
                sb.Append(normalized, i, Math.Min(2, normalized.Length - i));
            }

            return sb.ToString();
        }
    }
}