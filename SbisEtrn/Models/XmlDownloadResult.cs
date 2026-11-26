using SbisEtrn.Models;

namespace SbisEtrn.Models
{
    /// <summary>
    /// Результат скачивания XML: распарсенные данные + сырые байты + имя файла.
    /// Введён вместо out-параметров, которые запрещены в async-методах.
    /// </summary>
    public class XmlDownloadResult
    {
        /// <summary>Распарсенные данные из XML.</summary>
        public EtrnXmlData Data { get; set; }

        /// <summary>Сырые байты XML (в исходной кодировке).</summary>
        public byte[] RawBytes { get; set; }

        /// <summary>Имя XML-файла (если сервер вернул Content-Disposition).</summary>
        public string FileName { get; set; }

        /// <summary>Декодированный текст XML (UTF-8).</summary>
        public string DecodedXml { get; set; }
    }
}