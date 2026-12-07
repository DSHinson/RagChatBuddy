using ICM.IngestionService;
using Microsoft.Extensions.AI;

var builder = Host.CreateApplicationBuilder(args);

builder.AddOllamaApiClient("embeddings")
    .AddEmbeddingGenerator()
    .UseOpenTelemetry(configure: c => c.EnableSensitiveData = builder.Environment.IsDevelopment());

builder.AddServiceDefaults();
string connstring = builder.Configuration.GetConnectionString("vector-store") ?? throw new ArgumentNullException("Connection string 'vector-store' not found in configuration.");
builder.Services.AddSqliteVectorStore(_ => connstring);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
