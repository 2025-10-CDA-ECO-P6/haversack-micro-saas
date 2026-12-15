using Microsoft.Extensions.Logging;

namespace Haversack.Infrastructure.Core.UnitTests.Common;

internal sealed record LoggedEntry(LogLevel Level, string Message, Exception? Exception);
