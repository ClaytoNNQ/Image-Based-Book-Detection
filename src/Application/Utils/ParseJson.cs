using ImageBasedBookDetection.Models;
using Newtonsoft.Json.Linq;

namespace ImageBasedBookDetection.Application.Utils;

public static class ParseJson
{
    public static Prediction ParseJsonForPrediction(string jsonString)
    {
        JObject jsonObject = JObject.Parse(jsonString);

        var prediction = jsonObject["predictions"]![0];

        var x = prediction!["x"]!.ToObject<double>();
        var y = prediction["y"]!.ToObject<double>();
        var width = prediction["width"]!.ToObject<double>();
        var height = prediction["height"]!.ToObject<double>();

        var result = new Prediction
        {
            x = x,
            y = y,
            width = width,
            height = height
        };

        return result;
    }
}
