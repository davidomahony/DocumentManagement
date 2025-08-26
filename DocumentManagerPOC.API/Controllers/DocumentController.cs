using DocumentManagementPOC.Core.Repositories;
using DocumentManagementPOC.Dtos.Document;
using DocumentManagerPOC.API.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagerPOC.API.Controllers;

[ApiController]
[Route("document")]
public class DocumentController : ControllerBase
{
    private readonly IDocumentRepository documentRepository;

    public DocumentController(IDocumentRepository documentRepository)
    {
        this.documentRepository = documentRepository;
    }

    [HttpGet("{id:guid}")]
    public ActionResult<DocumentDto> Get(Guid id)
    {
        var document = this.documentRepository.Get(id);
        if (document == null) return NotFound();

        return Ok(document.ToDto());
    }
}
