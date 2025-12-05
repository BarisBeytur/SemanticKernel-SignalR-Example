using Microsoft.SemanticKernel;
using SemanticKernel.SignalR.Streaming.Handler.Example.ViewModels;
using System.ComponentModel;
using System.Text.Json;

namespace SemanticKernel.SignalR.Streaming.Handler.Example.Plugins
{
    public class ProductsPlugin(HttpClient httpClient)
    {
        [KernelFunction("bestSellingProducts")]
        [Description("En çok satan ürünlerin listesini ve satış adetlerini getirir.")]
        [return: Description("Ürün adı ve satış adedini içeren JSON formatında liste.")]
        public async Task<string> BestSellingProducts()
        {
            var response = await httpClient.GetAsync("https://localhost:7217/best-selling-products");
            var result = await response.Content.ReadAsStringAsync();
            return result;
        }
    }
}
