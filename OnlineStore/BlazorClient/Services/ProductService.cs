using System.Net.Http.Json;
using Shared;

namespace BlazorClient.Services;

/// <summary>Клиент REST API товаров (BlazorServer/ProductsController).</summary>
public class ProductService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/products";

    public ProductService(HttpClient http) => _http = http;

    public async Task<List<Product>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<Product>>(BaseUrl) ?? new();

    public async Task<bool> CreateAsync(Product product)
    {
        var resp = await _http.PostAsJsonAsync(BaseUrl, product);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var resp = await _http.PutAsJsonAsync($"{BaseUrl}/{product.Id}", product);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var resp = await _http.DeleteAsync($"{BaseUrl}/{id}");
        return resp.IsSuccessStatusCode;
    }
}
