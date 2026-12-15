using Haversack.Application.Core.Common.Localization;
using Haversack.Presentation.Core;

namespace Haversack.Api.Common.Localization;

internal static class RequestLanguageExtensions
{
    public static IServiceCollection AddRequestLanguage(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentLanguage, RequestLanguage>();

        return services.AddLocalizationOptions();
    }
}
