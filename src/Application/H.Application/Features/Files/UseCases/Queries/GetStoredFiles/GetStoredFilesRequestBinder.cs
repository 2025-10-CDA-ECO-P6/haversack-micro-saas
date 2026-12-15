using Haversack.Application.Core.Common.Collections;
using Haversack.Application.Core.Common.Results;
using Haversack.Application.Features.Files.Model.Policies;
using Haversack.Application.Features.Files.Ports.StoredFileQueries;

namespace Haversack.Application.Features.Files.UseCases.Queries.GetStoredFiles;

public static class GetStoredFilesRequestBinder
{
    public static Result<FeaturePageRequest<StoredFileFilter>> Bind(GetStoredFilesQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        return CollectionBinding.Bind(
            query,
            StoredFileCollectionPolicy.Instance,
            () => StoredFileFilter.Create(query.Search, query.State),
            StoredFileCollectionPolicy.RegisteredAtField);
    }
}
