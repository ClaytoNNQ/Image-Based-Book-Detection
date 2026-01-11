using System.Net.Http.Headers;
using ImageBasedBookDetection.Config.AppSettings;

namespace ImageBasedBookDetection.BusinessLogic.APIServices;

public class ImgurUploadApi
{
    private readonly HttpClient _httpClient;
    public ImgurUploadApi(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<string> UploadImageAsync(string imagePath)
    {
        try
        {
            var fileBytes = File.ReadAllBytes(imagePath);
            var imageContent = new ByteArrayContent(fileBytes);
            imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

            var requestContent = new MultipartFormDataContent();
            requestContent.Add(imageContent, "image", Path.GetFileName(imagePath));

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Client-ID", AppSettings.ImgurClientId);
            var response = await _httpClient.PostAsync("https://api.imgur.com/3/upload", requestContent);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var imageUrl = ExtractImageUrl(jsonResponse);
                return imageUrl;
            }
            else
            {
                return "Image upload failed with status code: " + response.StatusCode;
            }
        }
        catch (Exception ex)
        {
            return "Error uploading image: " + ex.Message;
        }
    }

    private string ExtractImageUrl(string jsonResponse)
    {
        var startIndex = jsonResponse.IndexOf("\"link\":\"") + 8;
        var endIndex = jsonResponse.IndexOf("\"", startIndex);
        return jsonResponse.Substring(startIndex, endIndex - startIndex);
    }
}