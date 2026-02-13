using System.Net.Http.Json;
using StockMaster.Blazor.Models;

namespace StockMaster.Blazor.Services
{
    public class ProductService
    {
        private readonly HttpClient _http;

        public ProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task CreateProduct(ProductCreateDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/products", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create product: {error}");
            }
        }

        public async Task<List<ProductViewDto>> GetProducts()
        {
            var response = await _http.GetFromJsonAsync<ProductsResponse>("api/products");
            return response?.Data ?? new List<ProductViewDto>();
        }

        public async Task AddStock(AddStockDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/products/add-stock", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to add stock: {error}");
            }
        }

        public async Task RemoveStock(RemoveStockDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/products/remove-stock", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to remove stock: {error}");
            }
        }
    }

    public class ProductsResponse
    {
        public List<ProductViewDto> Data { get; set; } = new();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}