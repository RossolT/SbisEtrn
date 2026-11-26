// Пакет AlexMAS: конкретные классы ГОСТ-алгоритмов.
using GostCryptography.Gost_R3410;
using SbisEtrn.Helpers;
using SbisEtrn.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SbisEtrn.Services
{
    /// <summary>
    /// Криптографические операции ГОСТ: подпись хеша и расшифровка сессии.
    /// Работает с любым ГОСТ-носителем: CryptoPro CSP (реестр/HDIMAGE),
    /// Aktiv Rutoken Lite, JaCarta и др.
    /// </summary>
    public class CryptoService
    {
        private const string OidGostR3410_2001 = "1.2.643.2.2.19";
        private const string OidGostR3410_2012_256 = "1.2.643.7.1.1.1.1";
        private const string OidGostR3410_2012_512 = "1.2.643.7.1.1.1.2";

        // OID расширения Microsoft с данными о CSP контейнера.
        private const string OidCspProviderInfo1 = "1.3.6.1.4.1.311.17.1";
        private const string OidCspProviderInfo2 = "1.3.6.1.4.1.311.17.2";

        private const int ProviderTypeGost2012_256 = 75;
        private const int ProviderTypeGost2012_512 = 80;

        // Имена провайдеров, которые пробуем.
        private const string ProviderNameRutoken = "Aktiv Rutoken lite";
        private const string ProviderNameCryptoPro =
            "Crypto-Pro GOST R 34.10-2012 Cryptographic Service Provider";
        private const string ProviderNameCryptoProKC1 =
            "Crypto-Pro GOST R 34.10-2012 KC1 Cryptographic Service Provider";

        //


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

            Logger.Info($"--- Подпись ГОСТ через CAdESCOM ---");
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


        // ================================================================
        // Расшифровка ID сессии
        // ================================================================

        public string DecryptSessionId(string base64Encrypted, string certificateThumbprint)
        {
            if (string.IsNullOrWhiteSpace(base64Encrypted))
                throw new ArgumentException("Не указан зашифрованный идентификатор сессии.",
                    nameof(base64Encrypted));

            var cert = CertificateHelper.FindByThumbprint(certificateThumbprint);
            if (cert == null)
                throw new InvalidOperationException("Сертификат не найден в хранилище.");

            byte[] encrypted = Convert.FromBase64String(base64Encrypted);

            var envelopedCms = new EnvelopedCms();
            envelopedCms.Decode(encrypted);
            envelopedCms.Decrypt(new X509Certificate2Collection(cert));

            byte[] sessionBytes = envelopedCms.ContentInfo.Content;
            return Encoding.UTF8.GetString(sessionBytes);
        }

        // ================================================================
        // Формирование списка CspParameters
        // ================================================================

        private static List<CspParameters> BuildCandidates(
            X509Certificate2 cert, ContainerInfo fromExt)
        {
            var list = new List<CspParameters>();
            string thumb = CertificateHelper.NormalizeThumbprint(cert.Thumbprint);
            string keyOid = cert.PublicKey?.Oid?.Value;

            bool isGost2012_256 = keyOid == OidGostR3410_2012_256;
            bool isGost2012_512 = keyOid == OidGostR3410_2012_512;

            int defaultProviderType = isGost2012_512
                ? ProviderTypeGost2012_512
                : ProviderTypeGost2012_256;

            // ---------- 1. Rutoken (Aktiv Rutoken lite) ----------
            // Имя контейнера — короткое или полное.
            if (fromExt != null && !string.IsNullOrWhiteSpace(fromExt.ContainerName))
            {
                string shortName = ExtractShortName(fromExt.ContainerName);

                // Короткое имя + ProviderName = "Aktiv Rutoken lite"
                list.Add(new CspParameters
                {
                    ProviderName = ProviderNameRutoken,
                    KeyContainerName = shortName,
                    KeyNumber = 2,
                    Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
                });

                // Полное имя
                if (fromExt.ContainerName.Contains("\\"))
                {
                    list.Add(new CspParameters
                    {
                        ProviderName = ProviderNameRutoken,
                        KeyContainerName = fromExt.ContainerName,
                        KeyNumber = 2,
                        Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
                    });
                }
                else
                {
                    // Пробуем как с reader'ом по умолчанию для Rutoken lite
                    list.Add(new CspParameters
                    {
                        ProviderName = ProviderNameRutoken,
                        KeyContainerName =
                            @"\\.\Aktiv Rutoken lite 0\" + shortName,
                        KeyNumber = 2,
                        Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
                    });
                }
            }

            // ---------- 2. Rutoken с перебором reader'ов ----------
            // На случай, если имя контейнера мы знаем, но reader другой.
            if (fromExt != null && !string.IsNullOrWhiteSpace(fromExt.ContainerName))
            {
                string shortName = ExtractShortName(fromExt.ContainerName);
                string[] readers =
                {
                    @"\\.\Aktiv Rutoken lite 0\",
                    @"\\.\Aktiv Rutoken lite 1\",
                    @"\\.\Aktiv Rutoken lite 2\",
                };

                foreach (var reader in readers)
                {
                    list.Add(new CspParameters
                    {
                        ProviderName = ProviderNameRutoken,
                        KeyContainerName = reader + shortName,
                        KeyNumber = 2,
                        Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
                    });
                }
            }

            // ---------- 3. Стандартный CryptoPro: имя = отпечаток ----------
            list.Add(new CspParameters(defaultProviderType)
            {
                ProviderName = isGost2012_512
                    ? ProviderNameCryptoProKC1
                    : ProviderNameCryptoPro,
                KeyContainerName = thumb,
                KeyNumber = 2,
                Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
            });

            // ---------- 4. CryptoPro без ProviderName ----------
            list.Add(new CspParameters(defaultProviderType)
            {
                KeyContainerName = thumb,
                KeyNumber = 2,
                Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
            });

            // ---------- 5. CryptoPro с 80-м типом (на всякий случай) ----------
            if (isGost2012_256)
            {
                list.Add(new CspParameters(ProviderTypeGost2012_512)
                {
                    KeyContainerName = thumb,
                    KeyNumber = 2,
                    Flags = CspProviderFlags.UseExistingKey | CspProviderFlags.NoPrompt
                });
            }

            return list;
        }

        private static byte[] SignWith(X509Certificate2 cert, CspParameters cspParams,
            byte[] hash)
        {
            string keyOid = cert.PublicKey?.Oid?.Value;

            if (keyOid == OidGostR3410_2012_512)
            {
                using (var alg = new Gost_R3410_2012_512_AsymmetricAlgorithm(cspParams))
                    return alg.CreateSignature(hash);
            }

            if (keyOid == OidGostR3410_2012_256)
            {
                using (var alg = new Gost_R3410_2012_256_AsymmetricAlgorithm(cspParams))
                    return alg.CreateSignature(hash);
            }

            // ГОСТ Р 34.10-2001.
            using (var alg = new Gost_R3410_2001_AsymmetricAlgorithm(cspParams))
                return alg.CreateSignature(hash);
        }

        // ================================================================
        // Чтение расширения CSP Provider Info
        // ================================================================

        private class ContainerInfo
        {
            public int ProviderType;
            public string ContainerName;
        }

        private static ContainerInfo TryGetContainerInfoFromCert(X509Certificate2 cert)
        {
            foreach (var ext in cert.Extensions)
            {
                string oid = ext.Oid?.Value;
                if (oid != OidCspProviderInfo1 && oid != OidCspProviderInfo2)
                    continue;

                try
                {
                    var info = ParseCspProviderInfo(ext.RawData);
                    if (info != null && !string.IsNullOrWhiteSpace(info.ContainerName))
                        return info;
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Не удалось разобрать extension {oid}: {ex.Message}");
                }
            }

            return null;
        }

        /// <summary>
        /// ASN.1 структура:
        ///   SEQUENCE {
        ///     providerType  INTEGER
        ///     keyContainerName  UTF8String
        ///   }
        /// </summary>
        private static ContainerInfo ParseCspProviderInfo(byte[] data)
        {
            int pos = 0;

            // SEQUENCE
            if (pos >= data.Length || data[pos++] != 0x30)
                return null;

            int seqLen = ReadLength(data, ref pos);

            // INTEGER (providerType)
            if (pos >= data.Length || data[pos++] != 0x02)
                return null;
            int intLen = ReadLength(data, ref pos);

            int providerType = 0;
            for (int i = 0; i < intLen; i++)
                providerType = (providerType << 8) | data[pos++];

            // UTF8String (containerName)
            if (pos >= data.Length || data[pos++] != 0x0C)
                return null;
            int strLen = ReadLength(data, ref pos);

            if (pos + strLen > data.Length)
                return null;

            string name = Encoding.UTF8.GetString(data, pos, strLen);

            return new ContainerInfo
            {
                ProviderType = providerType,
                ContainerName = name
            };
        }

        private static int ReadLength(byte[] data, ref int pos)
        {
            int b = data[pos++];
            if ((b & 0x80) == 0) return b;

            int n = b & 0x7F;
            int len = 0;
            for (int i = 0; i < n; i++)
                len = (len << 8) | data[pos++];
            return len;
        }

        /// <summary>
        /// Из полного имени вида "\\.\Aktiv Rutoken lite 0\Ivanov_Ivan_Ivanovich_"
        /// достаёт часть после последнего слеша.
        /// </summary>
        private static string ExtractShortName(string containerName)
        {
            if (string.IsNullOrEmpty(containerName)) return containerName;

            int idx = containerName.LastIndexOf('\\');
            return idx >= 0 && idx < containerName.Length - 1
                ? containerName.Substring(idx + 1)
                : containerName;
        }

        // ================================================================
        // Диагностика
        // ================================================================

        private static void DumpAvailableContainers()
        {
            Logger.Info("=== Список доступных контейнеров КриптоПро CSP ===");

            string exePath = FindCsptestExe();
            if (exePath == null)
            {
                Logger.Warn("csptest.exe не найден.");
                return;
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = "-keyset -enum_cont -verifyc -fqcn",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.GetEncoding(1251),
                    StandardErrorEncoding = Encoding.GetEncoding(1251)
                };

                using (var process = Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit(10000);

                    if (!string.IsNullOrWhiteSpace(stdout)) Logger.Info(stdout);
                    if (!string.IsNullOrWhiteSpace(stderr)) Logger.Warn(stderr);
                }
            }
            catch (Exception ex)
            {
                Logger.Warn($"Не удалось запустить csptest.exe: {ex.Message}");
            }
        }

        private static string FindCsptestExe()
        {
            var candidates = new[]
            {
                @"C:\Program Files\Crypto Pro\CSP\csptest.exe",
                @"C:\Program Files (x86)\Crypto Pro\CSP\csptest.exe",
            };

            foreach (var p in candidates)
                if (File.Exists(p)) return p;

            return "csptest.exe";
        }
    }
}