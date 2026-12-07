

var builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<OllamaResource> ollama = builder.AddOllama("ollama").WithDataVolume();
IResourceBuilder<OllamaModelResource> chatModel = ollama.AddModel("chat", "llama3.2");
IResourceBuilder<OllamaModelResource> embeddingsModel = ollama.AddModel("embeddings", "all-minilm");

IResourceBuilder<SqliteResource> vectorstore = builder.AddSqlite("vector-store").WithSqliteWeb();

//builder.AddContainer("open-webui", "ghcr.io/open-webui/open-webui", "main")
//    .WithHttpEndpoint(3000, 8080, name: "http")
//    .WithEnvironment("OLLAMA_BASE_URL", ollama.GetEndpoint("http"))
//    .WithLifetime(ContainerLifetime.Persistent)
//    .WaitFor(ollama);

builder.AddDotnetProject("icmchatbuddy-api", "../IcmChatBuddy.Api/IcmChatBuddy.Api.csproj")
    .WithReference(chatModel)
    .WithReference(embeddingsModel)
    .WithReference(vectorstore)
    .WaitFor(chatModel)
    .WaitFor(embeddingsModel)
    .WaitFor(vectorstore);

builder.AddDotnetProject("icm-ingestionservice", "../ICM.IngestionService/ICMChatBuddy.ServiceWorker.csproj")
    .WithReference(embeddingsModel)
    .WithReference(vectorstore)
    .WaitFor(embeddingsModel)
    .WaitFor(vectorstore);

builder.Build().Run();
