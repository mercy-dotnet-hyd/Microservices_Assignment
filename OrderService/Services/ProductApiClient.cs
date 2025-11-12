using System.Net.Http;
using System.Net.Http.Json;
using ProductDto = OrderService.ProductServiceContract.ProductDto;

namespace OrderService.Services
{
    // Simple DTO matching ProductService output
    public class ProductApiClient
    {
        private readonly HttpClient _client;
        public ProductApiClient(HttpClient factory)
        {
            _client = factory;
        }

         
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var response = await _client.GetAsync($"api/products/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
    }
}