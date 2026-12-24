using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace SbisEtrn.Infrastructure
{
    public class CertificateInfo
    {
        public string Thumbprint { get; set; }
        public string Subject { get; set; }
        public string Issuer { get; set; }
        public DateTime NotBefore { get; set; }
        public DateTime NotAfter { get; set; }
        public bool HasPrivateKey { get; set; }
        public string SerialNumber { get; set; }

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Subject))
                    return Thumbprint;

                var parts = Subject.Split(',');
                var cn = parts.FirstOrDefault(p =>
                    p.TrimStart().StartsWith("CN=", StringComparison.OrdinalIgnoreCase));

                return cn != null ? cn.Trim().Substring(3) : Subject;
            }
        }

        public bool IsValid => DateTime.Now >= NotBefore && DateTime.Now <= NotAfter;

        public override string ToString()
            => $"{DisplayName} (до {NotAfter:dd.MM.yyyy})";
    }

    public static class CertificateHelper
    {
        public static List<CertificateInfo> GetAvailableCertificates()
        {
            var result = new List<CertificateInfo>();

            using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                foreach (var cert in store.Certificates)
                {
                    if (!cert.HasPrivateKey)
                        continue;

                    if (!HasDigitalSignatureUsage(cert))
                        continue;

                    result.Add(new CertificateInfo
                    {
                        Thumbprint = NormalizeThumbprint(cert.Thumbprint),
                        Subject = cert.Subject,
                        Issuer = cert.Issuer,
                        NotBefore = cert.NotBefore,
                        NotAfter = cert.NotAfter,
                        HasPrivateKey = cert.HasPrivateKey,
                        SerialNumber = cert.SerialNumber
                    });
                }

                store.Close();
            }

            return result
                .OrderByDescending(c => c.NotAfter)
                .ToList();
        }

        public static X509Certificate2 FindByThumbprint(string thumbprint)
        {
            if (string.IsNullOrWhiteSpace(thumbprint))
                return null;

            var normalized = NormalizeThumbprint(thumbprint);

            using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                var found = store.Certificates
                    .Cast<X509Certificate2>()
                    .FirstOrDefault(c =>
                        string.Equals(
                            NormalizeThumbprint(c.Thumbprint),
                            normalized,
                            StringComparison.OrdinalIgnoreCase));

                store.Close();
                return found;
            }
        }

        public static bool IsCertificateUsable(string thumbprint, out string error)
        {
            error = null;

            var cert = FindByThumbprint(thumbprint);
            if (cert == null)
            {
                error = "Сертификат с указанным отпечатком не найден в хранилище.";
                return false;
            }

            if (!cert.HasPrivateKey)
            {
                error = "У сертификата отсутствует закрытый ключ.";
                return false;
            }

            if (DateTime.Now < cert.NotBefore)
            {
                error = $"Сертификат ещё не вступил в силу (с {cert.NotBefore:dd.MM.yyyy}).";
                return false;
            }

            if (DateTime.Now > cert.NotAfter)
            {
                error = $"Срок действия сертификата истёк {cert.NotAfter:dd.MM.yyyy}.";
                return false;
            }

            return true;
        }

        public static string NormalizeThumbprint(string thumbprint)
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
        /// Возвращает ИНН из субъекта сертификата (если он там указан).
        /// Для сертификата ИП ИНН совпадает с ИНН организации.
        /// </summary>
        public static string GetCertificateInn(string thumbprint)
        {
            var cert = FindByThumbprint(thumbprint);
            return cert == null ? null : ExtractInnFromSubject(cert.Subject);
        }

        internal static string ExtractInnFromSubject(string subject)
        {
            if (string.IsNullOrWhiteSpace(subject)) return null;

            foreach (var part in subject.Split(','))
            {
                var trimmed = part.Trim();
                string value = null;

                if (trimmed.StartsWith("ИНН=", StringComparison.OrdinalIgnoreCase))
                    value = trimmed.Substring(4).Trim();
                else if (trimmed.StartsWith("INN=", StringComparison.OrdinalIgnoreCase))
                    value = trimmed.Substring(4).Trim();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace(" ", string.Empty);
                    return value.Length == 0 ? null : value;
                }
            }

            return null;
        }

        private static bool HasDigitalSignatureUsage(X509Certificate2 cert)
        {
            foreach (var ext in cert.Extensions)
            {
                if (ext is X509KeyUsageExtension keyUsage)
                {
                    return keyUsage.KeyUsages.HasFlag(X509KeyUsageFlags.DigitalSignature)
                        || keyUsage.KeyUsages.HasFlag(X509KeyUsageFlags.NonRepudiation);
                }
            }

            return true;
        }
    }
}