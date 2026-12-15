using Microsoft.Extensions.DependencyInjection;

namespace Haversack.Infrastructure.Core.Common.Saving.DomainEvents;

internal sealed class ChildScopeFactory(IServiceScopeFactory scopeFactory) : IChildScopeFactory
{
    public AsyncServiceScope CreateChildScope() => scopeFactory.CreateAsyncScope();
}
