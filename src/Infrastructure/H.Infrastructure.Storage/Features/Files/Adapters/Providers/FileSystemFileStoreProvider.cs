using Haversack.Application.Features.Files.Ports.FileContentInventory;
using Haversack.Application.Features.Files.Ports.FileContentStore;
using Haversack.Application.Features.Files.Ports.FileDirectTransfer;
using Haversack.Infrastructure.Storage.Features.Files.Access.Stores;
using Haversack.Infrastructure.Storage.Features.Files.Adapters.Inventories;
using Haversack.Infrastructure.Storage.Features.Files.Adapters.Transfers;
using Haversack.Infrastructure.Storage.Features.Files.Configuration.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Haversack.Infrastructure.Storage.Features.Files.Adapters.Providers;

internal static class FileSystemFileStoreProvider
{
    internal const string Name = "FileSystem";

    internal static IServiceCollection AddFileSystemFileStore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(new FileStoreProvider(Name, SignsUrls: false));

        services.AddOptions<FilesStorageFileSystemOptions>()
            .Bind(configuration.GetSection(FilesStorageFileSystemOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<FilesStorageFileSystemOptions>, FilesStorageFileSystemOptionsValidator>();

        services.AddScoped<IFileContentStore, FileSystemFileContentStore>();
        services.AddScoped<IFileContentInventory, FileSystemFileContentInventory>();
        services.AddScoped<IFileDirectTransfer, FileSystemFileDirectTransfer>();

        return services;
    }
}
