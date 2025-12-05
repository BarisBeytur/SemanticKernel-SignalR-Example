using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using SemanticKernel.SignalR.Streaming.Handler.Example.Hubs;
using SemanticKernel.SignalR.Streaming.Handler.Example.Plugins;
using SemanticKernel.SignalR.Streaming.Handler.Example.Services;
using SemanticKernel.SignalR.Streaming.Handler.Example.ViewModels;

var builder = WebApplication.CreateBuilder(args);

string apiKey = builder.Configuration["ModelSettings:Key"];
string modelId = "gemini-2.0-flash";

var kernelBuilder = Kernel.CreateBuilder();

kernelBuilder.AddGoogleAIGeminiChatCompletion(
    modelId: modelId,
    apiKey: apiKey);

kernelBuilder.Plugins.AddFromType<ProductsPlugin>();

kernelBuilder.Services.AddHttpClient<ProductsPlugin>();

var kernel = kernelBuilder.Build();

builder.Services.AddSingleton<IChatCompletionService>(sp =>
    kernel.GetRequiredService<IChatCompletionService>());

builder.Services.AddSingleton(kernel);


builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyMethod()
                                       .AllowAnyHeader()
                                       .AllowCredentials()
                                       .SetIsOriginAllowed(s => true)));

builder.Services.AddHttpClient();
builder.Services.AddSignalR();
builder.Services.AddSingleton<AIService>();

var app = builder.Build();
app.UseCors();

app.MapPost("/chat", async (AIService aiService, ChatRequestVM chatRequest, CancellationToken cancellationToken)
    => await aiService.GetMessageStreamAsync(chatRequest.Prompt, chatRequest.ConnectionId, cancellationToken));

app.MapHub<AIHub>("ai-hub");

app.Run();