using Haversack.Domain.Core.Common.Primitives;

namespace Haversack.Application.Core.Common.Ports;

public interface ICurrentUser
{
    UserId? UserId { get; }
}
