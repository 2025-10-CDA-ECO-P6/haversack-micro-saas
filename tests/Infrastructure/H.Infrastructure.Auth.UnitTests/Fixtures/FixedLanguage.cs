using Haversack.Application.Core.Common.Localization;

namespace Haversack.Infrastructure.Auth.UnitTests.Fixtures;

internal sealed class FixedLanguage(string tag) : ICurrentLanguage
{
    public string Tag => tag;
}
