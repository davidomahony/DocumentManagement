using DocumentManagementPOC.Core;
using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;
using DocumentManagementPOC.Core.Mocks;
using DocumentManagementPOC.Core.Repositories;
using DocumentManagementPOC.Dtos.Upload.Requests;
using DocumentManagementPOC.Dtos.Upload.Response;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagementPOC.API.Controllers;

[ApiController]
[Route("upload")]
public class UploadController : ControllerBase
{
    private readonly IDocumentRepository documentRepo;
    private readonly IUploadRepository uploadRepo;
    private readonly IUploadBatchRepository batchRepo;
    private readonly ISasService sasService;
    private readonly IUploadBlockRepository blockRepo;
    private readonly IMessageBus mockbus;

    public UploadController(IDocumentRepository documentRepo, IUploadRepository uploadRepo, IUploadBatchRepository batchRepo, ISasService sasService, IUploadBlockRepository blockRepo, IMessageBus mockbus)
    {
        this.documentRepo = documentRepo;
        this.uploadRepo = uploadRepo;
        this.batchRepo = batchRepo;
        this.sasService = sasService;
        this.blockRepo = blockRepo;
        this.mockbus = mockbus;
    }

    [HttpPost("session")]
    public ActionResult<CreateSessionResponseDto> CreateSession([FromBody] CreateSessionRequestDto req)
    {
        if (req.ProjectId == Guid.Empty || string.IsNullOrWhiteSpace(req.Path)) return BadRequest("invalid_request");

        var batch = this.batchRepo.Create(req.ProjectId, "poc");
        var doc = documentRepo.Create(req.ProjectId, batch.Id, req.Path.Trim(), req.ExpectedBytes);
        documentRepo.SetStatus(doc.Id, DocumentStatus.Uploading);

        var up = uploadRepo.CreateAttempt(doc.Id);
        uploadRepo.SetStatus(up.Id, UploadStatus.Running);

        var sas = sasService.Mint(doc.Id, up.Id, TimeSpan.FromMinutes(5));
        sas.PutBlockUrl = Url.ActionLink(nameof(PutBlock), "Upload", new { token = sas.Token })!;
        sas.ListBlocksUrl = Url.ActionLink(nameof(ListBlocks), "Upload", new { token = sas.Token })!;
        sas.CommitUrl = Url.ActionLink(nameof(Commit), "Upload", new { token = sas.Token })!;

        var response = new CreateSessionResponseDto()
        {
            BatchId = batch.Id,
            DocumentId = doc.Id,
            UploadId = up.Id,
            Token = sas.Token,
            ExpiresAt = sas.ExpiresAt,
            Endpoints = new EndpointsDto()
            {
                CommitUrl = Url.ActionLink(nameof(Commit), "Upload", new { token = sas.Token })!,
                PutUrl = Url.ActionLink(nameof(PutBlock), "Upload", new { token = sas.Token })!,
                ListUrl = Url.ActionLink(nameof(ListBlocks), "Upload", new { token = sas.Token })!
            },
            BlockIdPattern = "chunk-000000"
        };

        return Ok(response);
    }


    [HttpPut("putBlock")]
    public async Task<IActionResult> PutBlock([FromQuery] string token, [FromQuery] string blockId, CancellationToken ct)
    {
        if (!sasService.TryResolve(token, out var t)) return Unauthorized();

        if (string.IsNullOrWhiteSpace(blockId)) return BadRequest("blockId_required");

        await blockRepo.PutBlockAsync(t.UploadId, blockId, Request.Body, ct);

        return StatusCode(201);
    }


    [HttpGet("listBlocks")]
    public ActionResult<ListBlocksResponseDto> ListBlocks([FromQuery] string token)
    {
        if (!sasService.TryResolve(token, out var t))
            return Unauthorized();

        var blocks = blockRepo.ListBlocks(t.UploadId)
            .Select(b => new BlockDto { BlockId = b.BlockId, Size = b.Length })
            .ToList();

        var response = new ListBlocksResponseDto { Blocks = blocks };
        return Ok(response);
    }

    [HttpPost("commit")]
    public IActionResult Commit([FromQuery] string token, [FromBody] CommitBlocksRequestDto body)
    {
        if (!sasService.TryResolve(token, out var t))
            return Unauthorized();

        if (body?.BlockIds is null || body.BlockIds.Length == 0)
            return BadRequest("empty_block_list");

        var merged = blockRepo.Commit(t.UploadId, body.BlockIds);
        var doc = documentRepo.Get(t.DocumentId)!;

        documentRepo.SetBlobKey(doc.Id, $"memory://{t.UploadId:N}");
        documentRepo.SetStatus(doc.Id, DocumentStatus.Uploaded);
        uploadRepo.SetStatus(t.UploadId, UploadStatus.Succeeded);

        // this would be done by the blb storage
        mockbus.Publish("ingest", new BusMessage
        {
            Type = "UploadCommitted",
            CorrelationId = doc.Id.ToString(),
            Body = new UploadCommitted
            {
                DocumentId = doc.Id,
                ProjectId = doc.ProjectId,
                UploadId = t.UploadId,
                BlobKey = $"memory://{t.UploadId:N}"
            }
        });

        var response = new CommitBlocksResponseDto
        {
            DocumentId = doc.Id,
            UploadId = t.UploadId,
            CommittedBytes = (long)merged.Length,
        };

        return Accepted(response);
    }
}
