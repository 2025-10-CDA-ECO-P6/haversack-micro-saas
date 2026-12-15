using Haversack.Infrastructure.Core.Common.Saving.DomainEvents;
using Haversack.Presentation.Core.Common.Jobs;

namespace Haversack.Api.Common.Security;

internal sealed class ApiChildScopeFactory(
    IServiceScopeFactory scopeFactory,
    BackgroundScope backgroundScope) : IChildScopeFactory
{
    public AsyncServiceScope CreateChildScope() =>
        backgroundScope.IsActive
            ? scopeFactory.CreateBackgroundScope()
            : scopeFactory.CreateAsyncScope();
}
