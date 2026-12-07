using ICMChatBuddy.ServiceWorker.IngestionPipeline;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;

namespace ICM.IngestionService;

public class Worker(ILogger<Worker> logger, ILoggerFactory loggerFactory,IEmbeddingGenerator<string,Embedding<float>> embeddingGenerator, VectorStore vectorStore) : BackgroundService
{
    DirectoryInfo directoryInfo = new DirectoryInfo("Data");
    const string trackingFilePath = "tracking.txt";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

            await File.WriteAllTextAsync(trackingFilePath, string.Empty, stoppingToken);
        

        while (!stoppingToken.IsCancellationRequested)
        {

            HashSet<string> processedFiles = new HashSet<string>(await File.ReadAllLinesAsync(trackingFilePath, stoppingToken));
            IEnumerable<FileInfo> filesToProcess = directoryInfo.EnumerateFiles("*.md").Where(f => !processedFiles.Contains(f.Name));

            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                logger.LogInformation("Found {count} files in the directory.", filesToProcess.Count());
                logger.LogInformation("Files: {files}", string.Join(", ", filesToProcess.Select(f => f.Name)));
            }

            using VectorStoreWriter<string> writer = new VectorStoreWriter<string>(vectorStore,384, new VectorStoreWriterOptions
            { 
                CollectionName = "data-icm-chunks",
                DistanceFunction = DistanceFunction.CosineDistance,
                IncrementalIngestion = true
            });

            IngestionPipeline<string> ingestionPipeline = new IngestionPipeline<string>(
                    reader: new ICMReader(),
                    chunker:new SemanticSimilarityChunker(embeddingGenerator, options:new IngestionChunkerOptions(TiktokenTokenizer.CreateForModel("gpt-4o"))),
                    writer: writer,
                    loggerFactory: loggerFactory);

            await foreach (IngestionResult result in ingestionPipeline.ProcessAsync(filesToProcess, stoppingToken))
            {
                if (!result.Succeeded)
                { 
                    logger.LogError("Failed to process file {file}: {error}", result.DocumentId, result.Exception?.Message);
                }

            }

            await File.AppendAllLinesAsync(trackingFilePath, filesToProcess.Select(f => f.Name), stoppingToken);

            await Task.Delay(1000, stoppingToken);
        }
    }
}
