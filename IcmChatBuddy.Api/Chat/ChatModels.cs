using Microsoft.Extensions.VectorData;

namespace IcmChatBuddy.Api.Chat
{
    public sealed record ChatRequest(string Query = "");

    public sealed record ChatResponse(string Message = "", string Status = "");

    public sealed record IcmChunk
    {
        [VectorStoreKey]
        public string Key { get; set; } = string.Empty;

        [VectorStoreData]
        public string Content { get; set; } = string.Empty;

        [VectorStoreData]
        public string DocumentId { get; set; } = string.Empty;

        [VectorStoreData]
        public string? Context { get; set; }

        [VectorStoreVector(Dimensions: 384,DistanceFunction = DistanceFunction.CosineDistance)]
        public string Embedding { get; }

        public IcmChunk() { }

        public IcmChunk(
            string key,
            string content,
            string documentId,
            string? context = null)
        {
            Key = key;
            Content = content;
            DocumentId = documentId;
            Context = context;
        }
    }
}
