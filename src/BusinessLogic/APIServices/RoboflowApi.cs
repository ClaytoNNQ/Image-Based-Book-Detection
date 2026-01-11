using System.Text;
using ImageBasedBookDetection.Config.AppSettings;

namespace ImageBasedBookDetection.BusinessLogic.APIServices;

public class RoboflowApi
{
    private static readonly HttpClient _httpClient = new HttpClient();

    public async Task<string> PredictImage(string imagePath)
    {
        byte[] imageArray = File.ReadAllBytes(imagePath);
        string encoded = Convert.ToBase64String(imageArray);

        byte[] data = Encoding.ASCII.GetBytes(encoded);

        using var content = new ByteArrayContent(data);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");
        content.Headers.ContentLength = data.Length;

        string uploadURL = "https://detect.roboflow.com/" + AppSettings.RoboflowModel + "?api_key=" + AppSettings.RoboflowApiKey;

        using HttpResponseMessage response = await _httpClient.PostAsync(uploadURL, content);

        string responseContent = await response.Content.ReadAsStringAsync();

        return responseContent;
    }
}
