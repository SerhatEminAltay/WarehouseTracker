using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WarehouseTracker.Entities.DTOs;

namespace WarehouseTracker.WinForms.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7241/api";

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiClient()
        {
            _httpClient = new HttpClient();
        }

        // Tüm ürünleri getir
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            var response = await _httpClient.GetStringAsync($"{BaseUrl}/products");
            return JsonSerializer.Deserialize<List<ProductDto>>(response, _jsonOptions) ?? new List<ProductDto>();
        }

        // Tüm kutuları getir
        public async Task<List<BoxDto>> GetBoxesAsync()
        {
            var response = await _httpClient.GetStringAsync($"{BaseUrl}/boxes");
            return JsonSerializer.Deserialize<List<BoxDto>>(response, _jsonOptions) ?? new List<BoxDto>();
        }

        // Ürünü kutuya ata
        public async Task<(bool success, string message)> AssignProductToBoxAsync(int boxId, int productId)
        {
            var body = JsonSerializer.Serialize(new { productId });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BaseUrl}/boxes/{boxId}/assign", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            var message = result.GetProperty("message").GetString() ?? string.Empty;
            return (response.IsSuccessStatusCode, message);
        }

        // Kutu durumunu güncelle
        public async Task<(bool success, string message)> UpdateBoxStatusAsync(int boxId, int status)
        {
            var body = JsonSerializer.Serialize(new { status });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{BaseUrl}/boxes/{boxId}/status", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            var message = result.GetProperty("message").GetString() ?? string.Empty;
            return (response.IsSuccessStatusCode, message);
        }

        // Sevkiyat özetini getir
        public async Task<ShipmentSummaryDto> GetShipmentSummaryAsync()
        {
            var response = await _httpClient.GetStringAsync($"{BaseUrl}/shipment/summary");
            return JsonSerializer.Deserialize<ShipmentSummaryDto>(response, _jsonOptions) ?? new ShipmentSummaryDto();
        }
    }
}
