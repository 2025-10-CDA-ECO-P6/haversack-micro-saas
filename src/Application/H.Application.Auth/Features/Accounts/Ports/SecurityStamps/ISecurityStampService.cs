namespace Haversack.Application.Auth.Features.Accounts.Ports.SecurityStamps;

public interface ISecurityStampService
{
    Task<bool> RotateAsync(Guid userId, CancellationToken cancellationToken = default);
}
