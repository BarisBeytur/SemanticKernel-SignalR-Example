using Microsoft.SemanticKernel.ChatCompletion;
using System.Collections.Concurrent;

namespace SemanticKernel.SignalR.Streaming.Handler.Example.Services
{
    public static class HistoryService
    {
        private static readonly ConcurrentDictionary<string, ChatHistory> _chatHistories = new();

        public static ChatHistory GetChatHistory(string connectionId)
        {
            return _chatHistories.GetOrAdd(connectionId, _ => new ChatHistory());
        }

        public static void RemoveHistory(string connectionId)
        {
            _chatHistories.TryRemove(connectionId, out _);
        }
    }
}