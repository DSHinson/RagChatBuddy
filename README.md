# RagChatBuddy

RagChatBuddy is a .NET 10 sample application that uses retrieval-augmented generation (RAG) to answer questions about fictional incident management (ICM) records.

The solution combines an ASP.NET Core chat API, a background Markdown ingestion worker, Ollama models, SQLite vector storage, and .NET Aspire for local orchestration.

> The records under `ICM.IngestionService/Data` are fictional sample data for testing and demonstration purposes.

## Architecture

```text
                          .NET Aspire AppHost
                                  |
             +--------------------+--------------------+
             |                                         |
             v                                         v
      Chat API (.NET)                         Ingestion Worker (.NET)
             |                                         |
             +-------------------+---------------------+
                                 |
                         Ollama + SQLite
                  llama3.2 / all-minilm / vector data
```

- **IcmChatBuddy.AppHost** — Orchestrates Ollama, the chat API, the ingestion worker, and SQLite through .NET Aspire.
- **IcmChatBuddy.Api** — Exposes a chat endpoint backed by a chat model and a vector collection.
- **ICM.IngestionService** — Reads Markdown incident records, creates semantic chunks, generates embeddings, and stores them in SQLite.
- **IcmChatBuddy.ServiceDefaults** — Provides shared service discovery, health checks, resilience, and OpenTelemetry configuration.

## How It Works

1. .NET Aspire starts Ollama with the `llama3.2` chat model and `all-minilm` embedding model.
2. The ingestion worker scans `ICM.IngestionService/Data` for Markdown files.
3. Each document is read and split into semantically similar chunks.
4. Chunks are embedded and written to the `data-icm-chunks` SQLite vector collection.
5. The chat API receives a question and uses the ICM vector search tool to find relevant chunks.
6. The chat model generates a response from the retrieved incident information only.

The chat system prompt requires the model to call the search tool and prevents it from answering from external knowledge. If no useful incident data is retrieved, it returns:

```text
Not enough data in ICM history.
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET Aspire workload or tooling](https://learn.microsoft.com/dotnet/aspire/fundamentals/setup-tooling)
- Docker or a compatible container runtime
- Git

Ollama and SQLite are provided through the Aspire AppHost and do not need to be installed separately for local orchestration.

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/DSHinson/RagChatBuddy.git
cd RagChatBuddy
```

### 2. Restore dependencies

```bash
dotnet restore IcmChatBuddy.slnx
```

### 3. Run the Aspire application

```bash
dotnet run --project IcmChatBuddy.AppHost
```

The Aspire dashboard will open and display the API, ingestion worker, Ollama, and SQLite resources.

### 4. Open the API documentation

In Development mode, the API redirects `/` to the Scalar interface:

```text
http://localhost:<api-port>/scalar
```

The exact API port is assigned by Aspire and can be found in the dashboard.

## Chat API

### Request

```http
POST /api/Chat
Content-Type: application/json

{
  "query": "Which incidents involved payment outages?"
}
```

### Response

```json
{
  "message": "Diagnosis: ...",
  "status": "Success"
}
```

Example using `curl`:

```bash
curl -X POST http://localhost:<api-port>/api/Chat \
  -H "Content-Type: application/json" \
  -d '{"query":"What were the main root causes of the incidents?"}'
```

## Adding Incident Records

Place Markdown (`.md`) documents in:

```text
ICM.IngestionService/Data
```

The worker will:

- Discover Markdown files automatically.
- Track processed files in `tracking.txt`.
- Chunk and embed new documents.
- Store them in the `data-icm-chunks` collection.

Restarting the worker resets `tracking.txt` and recreates ingestion tracking on startup. The vector writer uses incremental ingestion for the collection.

## Project Structure

```text
.
├── IcmChatBuddy.AppHost/
│   ├── AppHost.cs                 # Aspire resource orchestration
│   └── IcmChatBuddy.AppHost.csproj
├── IcmChatBuddy.Api/
│   ├── Controllers/
│   │   └── ChatController.cs      # Chat endpoint and RAG tool
│   ├── Chat/
│   │   ├── ChatModels.cs          # Request, response, and vector records
│   │   └── OllamaResilienceHandlers.cs
│   ├── Program.cs                 # API and Ollama configuration
│   └── IcmChatBuddy.Api.csproj
├── ICM.IngestionService/
│   ├── Data/                      # Fictional Markdown incident records
│   ├── IngestionPipeline/
│   │   └── ICMReader.cs
│   ├── Worker.cs                  # Markdown ingestion background worker
│   └── ICMChatBuddy.ServiceWorker.csproj
├── IcmChatBuddy.ServiceDefaults/
│   └── Extensions.cs              # Shared Aspire defaults
├── IcmChatBuddy.slnx
└── aspire.config.json
```

## Technology Stack

- C# / .NET 10
- ASP.NET Core
- .NET Aspire 17
- Ollama
  - `llama3.2` for chat
  - `all-minilm` for embeddings
- SQLite with vector extensions
- Microsoft Semantic Kernel vector data connectors
- Microsoft.Extensions.AI
- Microsoft.Extensions.DataIngestion
- OpenTelemetry
- Scalar API documentation

## Configuration

The AppHost defines the following shared resources:

| Resource | Name | Purpose |
|---|---|---|
| Ollama chat model | `chat` / `llama3.2` | Generates chat responses |
| Ollama embedding model | `embeddings` / `all-minilm` | Generates 384-dimensional embeddings |
| SQLite vector store | `vector-store` | Stores and searches incident chunks |

Connection information and resource references are injected into projects through Aspire resource references. Application settings can be added to each project's `appsettings.json` or `appsettings.Development.json` files.

## Development Endpoints

The API includes the shared Aspire health endpoint mapping:

- `/health` — Complete readiness check
- `/alive` — Liveness check
- `/scalar` — API documentation (Development environment)
- `/openapi/v1.json` — OpenAPI document (Development environment)

## Notes

- This is a demonstration repository and uses fictional incident data.
- The vector chunk model declares 384-dimensional embeddings, matching the `all-minilm` embedding output used by the solution.
- The project targets .NET 10 and uses preview packages for parts of the data ingestion and vector integration stack.
- Package versions may require matching preview feeds or SDK tooling depending on your local .NET setup.
