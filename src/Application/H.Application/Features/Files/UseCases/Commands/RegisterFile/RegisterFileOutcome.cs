using Haversack.Application.Features.Files.Ports.FileDirectTransfer;

namespace Haversack.Application.Features.Files.UseCases.Commands.RegisterFile;

public sealed record RegisterFileOutcome(Guid StoredFileId, IssuedUploadGrant Upload);
