using Microsoft.Extensions.Http.Resilience;

namespace IcmChatBuddy.Api.Chat
{
    public static class OllamaResilienceHandlers
    {
        public static IServiceCollection AddOllamaResilianceHandlers(this IServiceCollection services)
        {
            services.ConfigureHttpClientDefaults(HttpClient => {
#pragma warning disable EXTEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
                HttpClient.RemoveAllResilienceHandlers();
#pragma warning restore EXTEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
                HttpClient.AddStandardResilienceHandler(options => {
                    options.AttemptTimeout.Timeout = TimeSpan.FromMinutes(5);
                    options.CircuitBreaker.SamplingDuration = TimeSpan.FromMinutes(10);
                    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(10);
                });
            });
            return services;
        }
    }
}
