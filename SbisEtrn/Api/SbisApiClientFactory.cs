using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SbisEtrn.Api
{
    public static class SbisApiClientFactory
    {
        public static ISbisApiClient Create(SbisApiSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            var http = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds)
            };

            http.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            http.DefaultRequestHeaders.UserAgent.ParseAdd("SbisEtrn/1.0");

            return new SbisApiClient(http, settings);
        }
    }
}