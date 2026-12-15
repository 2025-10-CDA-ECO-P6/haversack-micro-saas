using System.Linq.Expressions;
using Haversack.Application.Features.Files.Model.Dtos;
using Haversack.Application.Features.Files.Model.Policies;
using Haversack.Infrastructure.Persistence.Common.Queries;
using Haversack.Infrastructure.Persistence.Features.Files.Rows.Models;

namespace Haversack.Infrastructure.Persistence.Features.Files.Access.Queries;

internal static class StoredFileSortMap
{
    public static SortTable<StoredFileRecord, StoredFileDto> Table { get; } =
        new SortTable<StoredFileRecord, StoredFileDto>(record => record.Id, file => file.Id)
            .Keyset(
                StoredFileCollectionPolicy.NameField,
                record => record.Name,
                file => file.Name,
                after: AfterName,
                before: BeforeName)
            .Keyset(
                StoredFileCollectionPolicy.RegisteredAtField,
                record => record.RegisteredAt,
                file => file.RegisteredAt,
                after: AfterRegisteredAt,
                before: BeforeRegisteredAt)
            .OffsetOnly(StoredFileCollectionPolicy.AvailableAtField, record => record.AvailableAt);

    private static Expression<Func<StoredFileRecord, bool>> AfterName(string name, Guid id) =>
        record => record.Name.CompareTo(name) > 0 || (record.Name == name && record.Id.CompareTo(id) > 0);

    private static Expression<Func<StoredFileRecord, bool>> BeforeName(string name, Guid id) =>
        record => record.Name.CompareTo(name) < 0 || (record.Name == name && record.Id.CompareTo(id) < 0);

    private static Expression<Func<StoredFileRecord, bool>> AfterRegisteredAt(DateTimeOffset registeredAt, Guid id) =>
        record =>
            record.RegisteredAt.CompareTo(registeredAt) > 0
            || (record.RegisteredAt == registeredAt && record.Id.CompareTo(id) > 0);

    private static Expression<Func<StoredFileRecord, bool>> BeforeRegisteredAt(DateTimeOffset registeredAt, Guid id) =>
        record =>
            record.RegisteredAt.CompareTo(registeredAt) < 0
            || (record.RegisteredAt == registeredAt && record.Id.CompareTo(id) < 0);
}
