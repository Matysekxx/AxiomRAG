using AxiomRAG.Domain.Interfaces;
using AxiomRAG.Infrastructure;
using AxiomRAG.Infrastructure.Embedding;
using AxiomRAG.Infrastructure.LLM;
using AxiomRAG.Infrastructure.VectorStore;
using AxiomRAG.Service.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var ollamaBaseUrl = builder.Configuration.GetValue<string>("Ollama:BaseUrl") ?? "http://localhost:11434";

builder.Services.AddHttpClient<ILLMProvider, OllamaLLMProvider>(client => client.BaseAddress = new Uri(ollamaBaseUrl));
builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client => client.BaseAddress = new Uri(ollamaBaseUrl));
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
builder.Services.AddScoped<IRagService, RagService>();

var app = builder.Build();

app.MapRagEndpoints();

app.Run();
