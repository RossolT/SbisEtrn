using System;
using SbisEtrn.Infrastructure;

namespace SbisEtrn.Api
{
    public static class SbisApiClientFactory
    {
        public static ISbisApiClient Create(SbisApiSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            var http = HttpClientFactory.Create(settings.TimeoutSeconds);
            return new SbisApiClient(http, settings);
        }
    }
}
