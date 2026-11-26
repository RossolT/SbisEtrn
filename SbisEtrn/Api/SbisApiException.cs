using System;
using System.Runtime.Serialization;

namespace SbisEtrn.Api
{
    /// <summary>
    /// Исключение, возникающее при ошибке API СБИС.
    /// </summary>
    [Serializable]
    public class SbisApiException : Exception
    {
        /// <summary>
        /// Код ошибки, возвращённый API СБИС.
        /// </summary>
        public int Code { get; }

        // ---------- Стандартные конструкторы ----------

        public SbisApiException()
        {
        }

        public SbisApiException(string message)
            : base(message)
        {
        }

        public SbisApiException(string message, Exception inner)
            : base(message, inner)
        {
        }

        // ---------- Специализированные конструкторы ----------

        public SbisApiException(int code, string message)
            : base(message)
        {
            Code = code;
        }

        public SbisApiException(int code, string message, Exception inner)
            : base(message, inner)
        {
            Code = code;
        }

        // ---------- Сериализация ----------

        protected SbisApiException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Code = info.GetInt32(nameof(Code));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null)
                throw new ArgumentNullException(nameof(info));

            info.AddValue(nameof(Code), Code);
            base.GetObjectData(info, context);
        }
    }
}