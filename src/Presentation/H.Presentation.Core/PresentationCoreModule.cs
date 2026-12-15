using Haversack.Application.Core.Common.Localization;
using Haversack.Application.Core.Common.Ports;
using Haversack.Presentation.Core.Common.Localization;
using Haversack.Presentation.Core.Common.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Haversack.Presentation.Core;

public static class PresentationCoreModule
{
    public static IServiceCollection AddLocalizationOptions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<LocalizationOptions>()
            .BindConfiguration(LocalizationOptions.SectionName)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<LocalizationOptions>, LocalizationOptionsValidator>();
        services.TryAddScoped<ICurrentLanguage, ConfiguredLanguage>();

        return services;
    }

    public static IServiceCollection AddNoCallerIdentity(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ICurrentUser, NoCallerCurrentUser>();

        return services;
    }
}
