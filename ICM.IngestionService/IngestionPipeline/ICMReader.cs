using Microsoft.Extensions.DataIngestion;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ICMChatBuddy.ServiceWorker.IngestionPipeline
{
    internal sealed class ICMReader : IngestionDocumentReader
    {
        private readonly MarkdownReader _MDReader = new MarkdownReader();

        public override Task<IngestionDocument> ReadAsync(Stream source, string identifier, string mediaType, CancellationToken cancellationToken = default)
        {
            Debug.WriteLine(identifier);
            Debug.WriteLine(mediaType);
            return _MDReader.ReadAsync(source, identifier, mediaType, cancellationToken);
        }
    }
}
