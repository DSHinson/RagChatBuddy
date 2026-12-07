using ICM.IngestionService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddOllamaApiClient("embeddings").AddEmbeddingGenerator();
builder.AddServiceDefaults();
string connstring = builder.Configuration.GetConnectionString("vector-store") ?? throw new ArgumentNullException("Connection string 'vector-store' not found in configuration.");
builder.Services.AddSqliteVectorStore(_ => connstring);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
