using Haversack.Application.Auth.Features.Sessions.Ports.SessionTokens;

namespace Haversack.Application.Auth.Features.Sessions.Ports.CurrentSession;

public interface ICurrentSession
{
    Guid? SessionId { get; }

    DateTimeOffset? AuthenticatedAt { get; }

    SessionClient Client { get; }
}
