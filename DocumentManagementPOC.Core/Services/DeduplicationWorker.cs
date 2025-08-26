using DocumentManagementPOC.Core;
using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;
using DocumentManagementPOC.Core.Mocks;
using DocumentManagementPOC.Core.Repositories;
using DocumentManagementPOC.Core.Services;
using Microsoft.Extensions.Hosting;

namespace DocumentManagementPOC.API.Workers;

public sealed class DeduplicationWorker : BackgroundService
{
    private readonly IMessageBus messageBUs;
    private readonly IDocumentRepository documentRepository;
    private readonly InMemoryStore memoryStore;
    private readonly IHashService hash;

    public DeduplicationWorker(IMessageBus messageBUs, IDocumentRepository documentRepository, InMemoryStore memoryStore, IHashService hash)
    {
        this.messageBUs = messageBUs;
        this.documentRepository = documentRepository;
        this.memoryStore = memoryStore;
        this.hash = hash;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var msg in this.messageBUs.Subscribe("ingest", stoppingToken))
        {
            if (msg.Type != "UploadCommitted") continue;

            var evt = (UploadCommitted)msg.Body;
            var doc = this.documentRepository.Get(evt.DocumentId);
            if (doc is null) continue;

            this.documentRepository.SetStatus(doc.Id, DocumentStatus.Processing);


            if (!this.memoryStore.Committed.TryGetValue(evt.UploadId, out var bytes)) bytes = Array.Empty<byte>();
            var sha = hash.Sha256Hex(bytes);
            this.documentRepository.SetHash(doc.Id, sha);


            var document = this.documentRepository.TryGetReferenceByHash(evt.ProjectId, sha, doc.Id);
            if (document != null)
            {
                doc.DuplicateOf = document.Id;            
                this.documentRepository.SetStatus(doc.Id, DocumentStatus.Duplicate);
            }
            else
            {
                this.documentRepository.SetStatus(doc.Id, DocumentStatus.Ready);
            }
        }
    }
}
