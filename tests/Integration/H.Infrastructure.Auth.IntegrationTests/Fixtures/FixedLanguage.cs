using Haversack.Application.Core.Common.Localization;

namespace Haversack.Infrastructure.Auth.IntegrationTests.Fixtures;

internal sealed class FixedLanguage(string tag) : ICurrentLanguage
{
    public string Tag => tag;
}
