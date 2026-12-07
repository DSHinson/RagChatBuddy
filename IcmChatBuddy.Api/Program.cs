using IcmChatBuddy.Api.Chat;
using Microsoft.Extensions.AI;
using Scalar.AspNetCore;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddOllamaApiClient("chat")
            .AddChatClient()
            .UseFunctionInvocation()
            .UseOpenTelemetry(configure: c => c.EnableSensitiveData = builder.Environment.IsDevelopment());

        builder.AddOllamaApiClient("embeddings")
            .AddEmbeddingGenerator()
            .UseOpenTelemetry(configure: c => c.EnableSensitiveData = builder.Environment.IsDevelopment());

        builder.AddServiceDefaults();
        string connstring = builder.Configuration.GetConnectionString("vector-store") ?? throw new ArgumentNullException("Connection string 'vector-store' not found in configuration.");
        builder.Services.AddSqliteCollection<string, IcmChunk>("data-icm-chunks", connstring);
        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddOllamaResilianceHandlers();

        var app = builder.Build();

        app.MapDefaultEndpoints();


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
            app.MapGet("/", () => Results.Redirect("/scalar"));
        }
        else
        {
            app.MapGet("/", () => Results.Ok(new
            {
                Application = "IcmChatBuddy.Api",
                Status = "Running"
            }));
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        app.Run();
    }
}