using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using CRUD.Models;

public class OcrService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OcrService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OcrSpaceApiKey"];  // Store API key securely (e.g., appsettings.json)
    }

    public async Task<string> GetTextFromImageAsync(byte[] imageBytes)
    {
        var url = "https://api.ocr.space/parse/image";  // OCR Space API endpoint

        using (var content = new MultipartFormDataContent())
        {
            content.Add(new ByteArrayContent(imageBytes), "file", "image.png");
            content.Add(new StringContent(_apiKey), "apikey");

            // Send the request
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("OCR API request failed.");
            }

            // Get the response content
            var responseContent = await response.Content.ReadAsStringAsync();
            var parsedResponse = JsonConvert.DeserializeObject<OcrApiResponse>(responseContent);

            if (parsedResponse?.ParsedResults?.Length > 0)
            {
                return parsedResponse.ParsedResults[0].ParsedText; // Return recognized text
            }

            return "No text found.";
        }
    }
    //private string PostProcessOcrOutput(string text)
    //{
    //    Console.WriteLine($"Raw OCR Output: {text}");
    //    var lines = text.Split(new[] { "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
    //    lines = lines.Where(line => line.Length > 5).ToArray();
    //    text = string.Join("", lines);
    //    Console.WriteLine($"Cleaned OCR Output: {text}");

    //    // Apply OCR-specific corrections: Replace "O" with "0" in relevant parts of the string
    //    text = System.Text.RegularExpressions.Regex.Replace(text, @"[A-Z]{2}/[A-Z]{4}O", "$0");

    //    // Regex pattern to match the desired format [A-Z]{2}/[A-Z]{4}\d{6}
    //    string pattern = @"[A-Z]{2}/[A-Z]{4}\d{6}";

    //    var regex = new System.Text.RegularExpressions.Regex(pattern);
    //    var match = regex.Match(text);

    //    if (match.Success)
    //    {
    //        Console.WriteLine($"Regex Matched Text: {match.Value}");
    //        return match.Value;
    //    }

    //    Console.WriteLine($"No regex match found. Final processed text: {text}");
    //    return "INVALID_FORMAT";
    //}



}
