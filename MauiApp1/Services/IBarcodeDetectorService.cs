using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.Services
{
    public class BarcodeResponse
    {
        public string barcode_text { get; set; }
        public string barcode_image { get; set; }
    }

    public interface IBarcodeDetectorService
    {
        Task<BarcodeResponse> DetectBarcodeAsync(string imagePath);
    }

    public class BarcodeDetectorService : IBarcodeDetectorService
    {
        private readonly HttpClient _httpClient = new();

        public async Task<BarcodeResponse> DetectBarcodeAsync(string imagePath)
        {
            using var form = new MultipartFormDataContent();
            using var file = File.OpenRead(imagePath);
            var content = new StreamContent(file);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
            form.Add(content, "original_image", Path.GetFileName(imagePath));

            var response = await _httpClient.PostAsync("http://127.0.0.1:8080/detect", form);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Detection failed: {json}");

            return System.Text.Json.JsonSerializer.Deserialize<BarcodeResponse>(json);
        }
    }
}
