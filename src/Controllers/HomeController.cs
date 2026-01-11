using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ImageBasedBookDetection.Models;
using ImageBasedBookDetection.BusinessLogic.APIServices;
using ImageBasedBookDetection.Application.CropImage;
using ImageBasedBookDetection.Application.Utils;

namespace ImageBasedBookDetection.Controllers;

public class HomeController : Controller
{
    private readonly RoboflowApi _roboflowApi;
    private readonly ImgurUploadApi _imgurUploadApi;
    private readonly CloudVisionAPI _cloudVisionAPI;
    private readonly OpenLibraryAPI _openLibraryAPI;
    private readonly RunCropImageScript _runCropImageScript;

    public HomeController(
        RoboflowApi roboflowApi,
        ImgurUploadApi imgurUploadApi,
        CloudVisionAPI cloudVisionAPI,
        OpenLibraryAPI openLibraryAPI,
        RunCropImageScript runCropImageScript)
    {
        _roboflowApi = roboflowApi;
        _imgurUploadApi = imgurUploadApi;
        _cloudVisionAPI = cloudVisionAPI;
        _openLibraryAPI = openLibraryAPI;
        _runCropImageScript = runCropImageScript;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ProcessImage(ImageModel model)
    {
        try
        {
            if (model.Image == null || model.Image.Length == 0) return Json(new { success = false, message = "Görsel alınamadı." });

            var fileName = $"{Guid.NewGuid()}.jpg";
            var filePath = Path.Combine(Path.GetTempPath(), fileName);

            await using (var stream = System.IO.File.Create(filePath))
            {
                await model.Image.CopyToAsync(stream);
            }

            string predictionResult = await _roboflowApi.PredictImage(filePath);
            if (string.IsNullOrWhiteSpace(predictionResult))
                return Json(new { success = false, message = "Kitap bulunamadı" });

            Prediction prediction = ParseJson.ParseJsonForPrediction(predictionResult);

            string croppedPath = _runCropImageScript
                .Execute(filePath, prediction)
                .Trim();

            string imgurUrl = await _imgurUploadApi.UploadImageAsync(croppedPath);
            string amazonUrl = await _cloudVisionAPI.GoogleLensAmazonDatas(imgurUrl);

            string isbn = amazonUrl.Split('/').Last();

            var finalResult = await _openLibraryAPI.GetBookInfoByISBN(isbn);

            return Json(new
            {
                success = true,
                data = finalResult,
                isbn = "ISBN:" + isbn
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = "İşlem sırasında hata oluştu",
                detail = ex.Message
            });
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
