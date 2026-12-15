using Haversack.Application.Features.Files.Ports.FileContentInventory;
using Haversack.Application.Features.Files.Ports.FileContentStore;
using Haversack.Infrastructure.Storage.UnitTests.Features.Files.Contracts;
using Xunit;

namespace Haversack.Api.IntegrationTests.Storage;

[Collection(ObjectStoreCollectionDefinition.Name)]
public sealed class ObjectInventoryTests(ObjectStoreFixture fixture) : FileContentInventoryContract
{
    protected override IFileContentStore Store => fixture.Content;

    protected override IFileContentInventory Inventory => fixture.Inventory;

    protected override string NewPrefix() => ObjectStoreFixture.UniquePrefix("inventory");
}
