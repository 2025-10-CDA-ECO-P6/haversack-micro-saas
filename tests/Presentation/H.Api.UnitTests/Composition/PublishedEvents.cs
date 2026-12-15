using Haversack.Domain.Core.Common.Events;
using Microsoft.Data.Sqlite;

namespace Haversack.Api.UnitTests.Composition;

internal sealed record Publication(IDomainEvent Event, bool ListWasCommitted);

internal sealed class PublishedEvents(string businessDatabase)
{
    private readonly Lock _gate = new();
    private readonly List<Publication> _publications = [];

    public IReadOnlyList<Publication> All
    {
        get
        {
            lock (_gate)
            {
                return [.. _publications];
            }
        }
    }

    public IReadOnlyList<TEvent> OfType<TEvent>()
        where TEvent : IDomainEvent => [.. All.Select(publication => publication.Event).OfType<TEvent>()];


    public async Task<int> ExecuteAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = new SqliteConnection(businessDatabase);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
