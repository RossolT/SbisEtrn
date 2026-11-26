using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SbisEtrn.Infrastructure
{
    /// <summary>
    /// Фабрика для создания HttpClient, настроенного под API СБИС.
    /// </summary>
    public static class HttpClientFactory
    {
        /// <summary>
        /// Создаёт HttpClient с настройками по умолчанию:
        /// gzip/deflate, таймаут, User-Agent и Accept: application/json.
        /// </summary>
        public static HttpClient Create(int timeoutSeconds = 30)
        {
            if (timeoutSeconds <= 0)
                timeoutSeconds = 30;

            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                AllowAutoRedirect = true,
                UseCookies = true,
                CookieContainer = new CookieContainer()
            };

            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(timeoutSeconds)
            };

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            client.DefaultRequestHeaders.AcceptEncoding.Clear();
            client.DefaultRequestHeaders.AcceptEncoding.Add(
                new StringWithQualityHeaderValue("gzip"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(
                new StringWithQualityHeaderValue("deflate"));

            client.DefaultRequestHeaders.UserAgent.Clear();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SbisEtrn/1.0 (.NET Framework 4.7)");

            return client;
        }
    }
}