using Microsoft.Extensions.DependencyInjection;

namespace Haversack.Infrastructure.Core.Common.Saving.DomainEvents;

public interface IChildScopeFactory
{
    AsyncServiceScope CreateChildScope();
}
