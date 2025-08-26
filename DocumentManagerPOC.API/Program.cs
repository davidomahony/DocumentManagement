// DocumentManagementPOC.API/Program.cs
using DocumentManagementPOC.API.Workers;
using DocumentManagementPOC.Core;
using DocumentManagementPOC.Core.Mocks;
using DocumentManagementPOC.Core.Repositories;
using DocumentManagementPOC.Core.Services;

namespace DocumentManagementPOC.API
{
    public partial class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<InMemoryStore>();
            builder.Services.AddSingleton<IMessageBus, MessageBus>();
            builder.Services.AddSingleton<ISasService, SasService>();
            builder.Services.AddSingleton<IUploadBlockRepository, InMemoryBlockStore>();
            builder.Services.AddSingleton<IDocumentRepository, DocumentRepository>();
            builder.Services.AddSingleton<IUploadRepository, UploadRepository>();
            builder.Services.AddSingleton<IUploadBatchRepository, UploadBatchRepository>();
            builder.Services.AddSingleton<IHashService, HashService>();

            // start the dedup worker inside the API
            builder.Services.AddHostedService<DeduplicationWorker>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }


        public sealed class ApiAssemblyMarker { }
    
}
