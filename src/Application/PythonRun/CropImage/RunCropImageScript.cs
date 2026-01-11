using ImageBasedBookDetection.Config.AppSettings;
using ImageBasedBookDetection.Models;

namespace ImageBasedBookDetection.Application.CropImage;

public class RunCropImageScript
{
    public string Execute(string imagePath, Prediction p)
    {
        return PythonCliRunner.Run(
            AppSettings.PythonPath!,
            "CropImage.py",
            imagePath,
            p.x.ToString(),
            p.y.ToString(),
            p.width.ToString(),
            p.height.ToString()
        );
    }
}
