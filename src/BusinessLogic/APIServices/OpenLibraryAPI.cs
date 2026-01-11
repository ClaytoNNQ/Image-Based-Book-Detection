using System.Text.Json;

namespace ImageBasedBookDetection.BusinessLogic.APIServices;

public class OpenLibraryAPI
{
    private readonly HttpClient client = new HttpClient();
    public async Task<JsonElement> GetBookInfoByISBN(string isbn)
    {
        string url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";

        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        string responseBody = await response.Content.ReadAsStringAsync();

        JsonDocument jsonResponse = JsonDocument.Parse(responseBody);
        return jsonResponse.RootElement;
    }
}