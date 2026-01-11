using System.Text;
using System.Text.Json;
using ImageBasedBookDetection.Config.AppSettings;
using Newtonsoft.Json;

namespace ImageBasedBookDetection.BusinessLogic.APIServices;

public class CloudVisionAPI
{
    private readonly HttpClient _httpClient;

    public CloudVisionAPI(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GoogleLensAmazonDatas(string imageUrl)
    {
        var base64Image = Convert.ToBase64String(
            await _httpClient.GetByteArrayAsync(imageUrl)
        );

        var request = new
        {
            requests = new[]
            {
                new
                {
                    image = new { content = base64Image },
                    imageContext = new
                    {
                        languageHints = new[] { "tr" },
                        webDetectionParams = new { includeGeoResults = true }
                    },
                    features = new[]
                    {
                        new { type = "WEB_DETECTION", maxResults = 5 }
                    }
                }
            }
        };

        var response = await _httpClient.PostAsync(
            $"https://vision.googleapis.com/v1/images:annotate?key={AppSettings.CloudVisionAPI}",
            new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json")
        );

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync()
        );

        return json.RootElement
            .GetProperty("responses")[0]
            .GetProperty("webDetection")
            .GetProperty("pagesWithMatchingImages")[0]
            .GetProperty("url")
            .GetString()!;
    }
}
