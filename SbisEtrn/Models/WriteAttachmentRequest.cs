namespace SbisEtrn.Models
{
    /// <summary>
    /// Запрос метода СБИС.ЗаписатьВложение — загрузка титула (Т3 и др.)
    /// в существующий документ ЭТрН.
    /// </summary>
    public class WriteAttachmentRequest
    {
        /// <summary>Идентификатор документа в Saby.</summary>
        public string DocumentId { get; set; }

        /// <summary>Имя файла (Saby может сформировать сам).</summary>
        public string FileName { get; set; }

        /// <summary>Содержимое XML в Base64 (windows-1251).</summary>
        public string XmlBase64 { get; set; }
    }
}