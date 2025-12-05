using Microsoft.AspNetCore.SignalR;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using SemanticKernel.SignalR.Streaming.Handler.Example.Hubs;

namespace SemanticKernel.SignalR.Streaming.Handler.Example.Services;

public class AIService(IHubContext<AIHub> hubContext, IChatCompletionService chatCompletionService, Kernel kernel)
{
    public async Task GetMessageStreamAsync(string prompt, string connectionId, CancellationToken? cancellationToken = default!)
    {
        GeminiPromptExecutionSettings geminiSettings = new()
        {
            Temperature = 0.7, 
            MaxTokens = 2048,
            ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions
        };

        var history = HistoryService.GetChatHistory(connectionId);
        history.AddUserMessage(prompt);

        string fullResponseContent = "";

        try
        {
            await foreach (var response in chatCompletionService.GetStreamingChatMessageContentsAsync(
                               history,
                               executionSettings: geminiSettings,
                               kernel: kernel,
                               cancellationToken: cancellationToken ?? CancellationToken.None))
            {
                if (cancellationToken.HasValue && cancellationToken.Value.IsCancellationRequested)
                    break;

                if (!string.IsNullOrEmpty(response.Content))
                {
                    await hubContext.Clients.Client(connectionId).SendAsync("ReceiveMessage", response.Content);
                    fullResponseContent += response.Content;
                }
            }
        }
        catch (Exception ex)
        {
            await hubContext.Clients.Client(connectionId).SendAsync("ReceiveMessage", $"Hata: {ex.Message}");
            Console.WriteLine($"Stream Hatası: {ex.Message}");
        }

        if (!string.IsNullOrEmpty(fullResponseContent))
        {
            history.AddAssistantMessage(fullResponseContent);
        }
    }
}
