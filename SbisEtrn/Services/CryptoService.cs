using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using System;

namespace SbisEtrn.Services
{
    /// <summary>
    /// Криптографические операции ГОСТ: подпись хеша через CAdESCOM.
    /// </summary>
    public class CryptoService
    {
        // ================================================================
        // Подпись хеша
        // ================================================================

        public string SignHash(string base64Hash, string certificateThumbprint)
        {
            if (string.IsNullOrWhiteSpace(base64Hash))
                throw new ArgumentException("Не указан хеш для подписи.", nameof(base64Hash));
            if (string.IsNullOrWhiteSpace(certificateThumbprint))
                throw new ArgumentException("Не указан отпечаток сертификата.", nameof(certificateThumbprint));

            var cert = CertificateHelper.FindByThumbprint(certificateThumbprint);
            if (cert == null)
                throw new InvalidOperationException("Сертификат не найден в хранилище.");

            // Хеш приходит в Base64, CAdESCOM ожидает hex-строку.
            byte[] hashBytes = Convert.FromBase64String(base64Hash);
            string hexHash = BitConverter.ToString(hashBytes).Replace("-", "");

            Logger.Info("--- Подпись ГОСТ через CAdESCOM ---");
            Logger.Info($"Сертификат: {cert.Subject}");
            Logger.Info($"Отпечаток: {cert.Thumbprint}");
            Logger.Info($"HEX-хеш (первые 32): {hexHash.Substring(0, Math.Min(32, hexHash.Length))}...");

            try
            {
                // 1. Создаём объект CPHashedData.
                var hashedData = new CAdESCOM.CPHashedData();

                // Приводим к ICPHashedData — там определены DataEncoding и SetHashValue.
                var iHashedData = (CAdESCOM.ICPHashedData)hashedData;

                // 2. Сначала задаём алгоритм хеширования (ГОСТ Р 34.11-2012/256 = 101).
                iHashedData.Algorithm = (CAPICOM.CAPICOM_HASH_ALGORITHM)101;

                // 3. Затем кодировку данных.
                iHashedData.DataEncoding = CAdESCOM.CADESCOM_CONTENT_ENCODING_TYPE.CADESCOM_BASE64_TO_BINARY;

                // 4. И только после этого передаём сам хеш.
                iHashedData.SetHashValue(hexHash);

                // 5. Создаём подписанта с нашим сертификатом.
                var signer = new CAdESCOM.CPSigner();
                signer.Certificate = GetCadesComCertificate(cert);

                // 6. Создаём объект для подписи и вызываем SignHash.
                var signedData = new CAdESCOM.CadesSignedData();
                signedData.ContentEncoding = CAdESCOM.CADESCOM_CONTENT_ENCODING_TYPE.CADESCOM_BASE64_TO_BINARY;

                // SignHash(hashedData, signer, cadesType) — 3 аргумента.
                // Первый аргумент приводим к CAPICOM.HashedData, так как метод ожидает именно его.
                string signatureBase64 = signedData.SignHash(
                    (CAPICOM.HashedData)iHashedData,
                    signer,
                    CAdESCOM.CADESCOM_CADES_TYPE.CADESCOM_CADES_BES);

                Logger.Info($"Подпись сформирована через CAdESCOM, длина base64: {signatureBase64.Length}");
                return signatureBase64;
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                Logger.Error("Ошибка CAdESCOM", ex);
                throw new InvalidOperationException(
                    "Не удалось сформировать подпись через CAdESCOM. " +
                    "Проверьте установку КриптоПро ЭЦП Browser plug-in (CADESCOM). " +
                    "Детали: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Находит сертификат в хранилище CAdESCOM по отпечатку.
        /// Использует интерфейс CPCertificate вместо класса CPCertificateClass.
        /// </summary>
        private static CAdESCOM.CPCertificate GetCadesComCertificate(
            System.Security.Cryptography.X509Certificates.X509Certificate2 cert)
        {
            var store = new CAdESCOM.CPStore();
            store.Open(
                CAPICOM.CAPICOM_STORE_LOCATION.CAPICOM_CURRENT_USER_STORE,
                "My",
                CAPICOM.CAPICOM_STORE_OPEN_MODE.CAPICOM_STORE_OPEN_READ_ONLY);

            try
            {
                string thumbprint = cert.Thumbprint.Replace(" ", "").ToUpperInvariant();
                foreach (CAdESCOM.CPCertificate c in store.Certificates)
                {
                    if (c.Thumbprint.Replace(" ", "").ToUpperInvariant() == thumbprint)
                        return c;
                }

                throw new InvalidOperationException(
                    $"Сертификат с отпечатком {cert.Thumbprint} не найден в хранилище CAdESCOM.");
            }
            finally
            {
                store.Close();
            }
        }
    }
}
