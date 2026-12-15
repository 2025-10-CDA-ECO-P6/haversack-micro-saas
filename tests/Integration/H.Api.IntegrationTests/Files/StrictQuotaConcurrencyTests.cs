using System.Net;
using System.Net.Http.Json;
using Haversack.Api.Features.Files.Contracts.Requests;
using Haversack.Api.IntegrationTests.Infrastructure;
using Haversack.Application.Core.Common.Ports;
using Haversack.Application.Features.Files.Configuration.Options;
using Haversack.Application.Features.Files.Ports.StoredFileQueries;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Domain.Features.Files.Model.Entities;
using Haversack.Domain.Features.Files.Model.ValueObjects;
using Haversack.Domain.Features.Files.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shouldly;
using Xunit;

namespace Haversack.Api.IntegrationTests.Files;

public sealed class StrictQuotaConcurrencyTests(ApiFixture fixture) : IntegrationTestBase(fixture)
{
    private const string _filesRoute = "/api/v1/files";
    private const string _category = "document";
    private const int _burst = 8;

    [Fact]
    public async Task ParallelRegistrations_InAStrictCategory_NeverExceedThePendingLimit()
    {
        var quota = Fixture.Factory.Services.GetRequiredService<IOptions<FilesOptions>>()
            .Value.Find(FileCategory.Create(_category))!.Quota;

        quota.IsStrict.ShouldBeTrue("the shipped document category is strict, which is what this test is about.");

        var (client, _, session) = await SignInAsync("burst");
        var owner = UserId.Create(session.UserId);

        await StorePendingAsync(owner, quota.MaxPendingUploads - 1);

        var responses = await Task.WhenAll(Enumerable.Range(0, _burst).Select(_ => RegisterAsync(client)));

        responses.Count(status => status == HttpStatusCode.Created).ShouldBe(1);
        responses.Count(status => status == HttpStatusCode.Conflict).ShouldBe(_burst - 1);

        var usage = await UsageForAsync(owner);
        usage.PendingCount.ShouldBe(quota.MaxPendingUploads);
    }

    private static async Task<HttpStatusCode> RegisterAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(
            new Uri(_filesRoute, UriKind.Relative),
            new RegisterFileRequest(_category, "quarterly-report.pdf", "application/pdf", 4_096, new string('a', 64)),
            TestToken);

        return response.StatusCode;
    }

    private async Task StorePendingAsync(UserId owner, int count)
    {
        await using var scope = Fixture.Factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IStoredFileRepository>();

        for (int index = 0; index < count; index++)
        {
            repository.Add(StoredFile.Register(
                owner,
                FileCategory.Create(_category),
                StoredFileDeclaration.Create(
                    StoredFileName.Create($"earlier-{index}.pdf"),
                    DeclaredMediaType.Create("application/pdf"),
                    FileSize.Create(4_096),
                    Sha256Checksum.Create(new string('a', Sha256Checksum.Length))),
                Fixture.Clock.GetUtcNow()));
        }

        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(TestToken);
    }

    private async Task<OwnerStorageUsage> UsageForAsync(UserId owner)
    {
        await using var scope = Fixture.Factory.Services.CreateAsyncScope();

        return await scope.ServiceProvider
            .GetRequiredService<IStoredFileQueries>()
            .GetUsageForOwnerAsync(owner, FileCategory.Create(_category), TestToken);
    }
}
