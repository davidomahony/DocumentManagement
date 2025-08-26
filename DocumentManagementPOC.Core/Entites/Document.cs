using DocumentManagementPOC.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Entites
{
    public class Document
    {
        /// <summary>
        /// Will be the key for the documents, we can have this as an int and encoded or guid I have opted for GUID here because we can display it in the URL less chance of collisions
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        ///  Project id 
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// Upload batch id
        /// </summary>
        public Guid BatchId { get; set; }

        public string Path { get; set; } = "";

        /// <summary>
        /// Expected bytes
        /// </summary>
        public long ExpectedBytes { get; set; }

        /// <summary>
        /// THe status of the document
        /// </summary>
        public DocumentStatus Status { get; set; }

        /// <summary>
        /// Blob key in data store
        /// </summary>
        public string? BlobKey { get; set; }   

        /// <summary>
        /// FIle content hash
        /// </summary>
        public string? ContentSha256 { get; set; }

        /// <summary>
        /// indicate which document it is a duplicate of
        /// </summary>
        public Guid? DuplicateOf { get; set; }

        /// <summary>
        /// obv
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        // should have created by aswell, no auth so no need
    }
}
