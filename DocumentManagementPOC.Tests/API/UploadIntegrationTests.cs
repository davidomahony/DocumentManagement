using DocumentManagementPOC.API;
using DocumentManagementPOC.Core.Enums;
using DocumentManagementPOC.Dtos.Document;
using DocumentManagementPOC.Dtos.Upload.Response;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DocumentManagementPOC.Tests;

[TestFixture]
public class UploadIntegrationTests
{
    private WebApplicationFactory<API.Program> factory = null!;
    private readonly JsonSerializerOptions jsonSettings = new(JsonSerializerDefaults.Web);

    [SetUp]
    public void SetUp()
    {
        factory = new WebApplicationFactory<API.Program>()
            .WithWebHostBuilder(_ => { });
    }

    [TearDown]
    public void TearDown() => factory.Dispose();

    [Test]
    public async Task UploadAndGetDocumentTest()
    {
        var client = factory.CreateClient();

        var sess = await CreateSessionAsync(client,
            projectId: Guid.Parse("00000000-0000-0000-0000-000000000001"),
            path: "folder/a.txt", expectedBytes: 12);

        await PutTwoBlocksAsync(client, sess.PutBlockUrl, "hello ", "world\n");
        await CommitAsync(client, sess.CommitUrl, ["chunk-000000", "chunk-000001"]);

        var final = await WaitForStatusAsync(client, sess.DocumentId,
            s => s is DocumentStatus.Ready or DocumentStatus.Duplicate);

        var fetched = await GetDocumentAsync(client, sess.DocumentId);

        Assert.That(fetched.Id, Is.EqualTo(sess.DocumentId));
        Assert.That(fetched.Status, Is.EqualTo(DocumentStatus.Ready));
        Assert.That(fetched.DuplicateOf, Is.Null);
        Assert.That(fetched.ContentSha256, Is.Not.Null.And.Not.Empty);
        Assert.That(fetched.BlobKey, Is.Not.Null.And.Not.Empty);
        Assert.That(fetched.Path, Is.EqualTo("folder/a.txt"));
        Assert.That(fetched.ExpectedBytes, Is.EqualTo(12));
    }

    [Test]
    public async Task DuplicateDetectionTest()
    {
        var client = factory.CreateClient();

        var sess1 = await CreateSessionAsync(client,
            projectId: Guid.Parse("00000000-0000-0000-0000-000000000001"),
            path: "folder/a.txt", expectedBytes: 12);

        await PutTwoBlocksAsync(client, sess1.PutBlockUrl, "hello ", "world\n");
        await CommitAsync(client, sess1.CommitUrl, ["chunk-000000", "chunk-000001"]);

        var final1 = await WaitForStatusAsync(client, sess1.DocumentId,
            s => s is DocumentStatus.Ready or DocumentStatus.Duplicate);

        Assert.That(final1.Status, Is.EqualTo(DocumentStatus.Ready), "first upload should become Ready (reference)");
        Assert.That(final1.DuplicateOf, Is.Null, "reference doc should not point to another doc");

        var sess2 = await CreateSessionAsync(client,
            projectId: final1.ProjectId, path: "folder/b.txt", expectedBytes: 12);

        await PutTwoBlocksAsync(client, sess2.PutBlockUrl, "hello ", "world\n");
        await CommitAsync(client, sess2.CommitUrl, ["chunk-000000", "chunk-000001"]);

        var final2 = await WaitForStatusAsync(client, sess2.DocumentId,
            s => s is DocumentStatus.Ready or DocumentStatus.Duplicate);

        Assert.That(final2.Status, Is.EqualTo(DocumentStatus.Duplicate), "second upload with same bytes should be Duplicate");
        Assert.That(final2.DuplicateOf, Is.EqualTo(final1.Id), "duplicate should point to the first doc");
        Assert.That(final2.ContentSha256, Is.EqualTo(final1.ContentSha256), "hashes should match");
    }

    private async Task<SessionResponse> CreateSessionAsync(HttpClient client, Guid projectId, string path, long expectedBytes)
    {
        var resp = await client.PostAsJsonAsync("/upload/session", new { projectId, path, expectedBytes });
        resp.EnsureSuccessStatusCode();
        var dto = await resp.Content.ReadFromJsonAsync<CreateSessionResponseDto>(jsonSettings);

        return new SessionResponse
        {
            DocumentId = dto!.DocumentId,
            UploadId = dto.UploadId,
            PutBlockUrl = dto.Endpoints.PutUrl,
            ListBlocksUrl = dto.Endpoints.ListUrl,
            CommitUrl = dto.Endpoints.CommitUrl
        };
    }

    private static async Task PutTwoBlocksAsync(HttpClient client, string putUrl, string a, string b)
    {
        var r1 = await client.PutAsync($"{putUrl}&blockId=chunk-000000",
            new StringContent(a, Encoding.UTF8, "application/octet-stream"));
        Assert.That((int)r1.StatusCode, Is.InRange(200, 299));

        var r2 = await client.PutAsync($"{putUrl}&blockId=chunk-000001",
            new StringContent(b, Encoding.UTF8, "application/octet-stream"));
        Assert.That((int)r2.StatusCode, Is.InRange(200, 299));
    }

    private static async Task CommitAsync(HttpClient client, string commitUrl, string[] blockIds)
    {
        var resp = await client.PostAsJsonAsync(commitUrl, new { blockIds });
        Assert.That(resp.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Accepted));
    }

    private async Task<DocumentDto> WaitForStatusAsync(HttpClient client, Guid documentId, Func<DocumentStatus, bool> done, int timeoutMs = 3000)
    {
        var start = Environment.TickCount;
        while (Environment.TickCount - start < timeoutMs)
        {
            var d = await GetDocumentAsync(client, documentId);
            if (done(d.Status)) return d;
            await Task.Delay(50);
        }
        var last = await GetDocumentAsync(client, documentId);
        Assert.Fail($"Document {documentId} did not reach a terminal state. Last status: {last.Status}");
        return null!;
    }

    private async Task<DocumentDto> GetDocumentAsync(HttpClient client, Guid id)
    {
        var resp = await client.GetAsync($"/document/{id}");
        resp.EnsureSuccessStatusCode();
        var dto = await resp.Content.ReadFromJsonAsync<DocumentDto>(jsonSettings);
        return dto!;
    }

    private sealed class SessionResponse
    {
        public Guid DocumentId { get; set; }
        public Guid UploadId { get; set; }
        public string PutBlockUrl { get; set; } = "";
        public string ListBlocksUrl { get; set; } = "";
        public string CommitUrl { get; set; } = "";
    }
}
