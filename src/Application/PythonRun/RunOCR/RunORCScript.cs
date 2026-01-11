using ImageBasedBookDetection.Config.AppSettings;

namespace ImageBasedBookDetection.Application.RunOCR;

public class RunORCScript
{
    public string Execute(string imagePath)
    {
        return PythonCliRunner.Run(
            AppSettings.PythonPath!,
            "ImageToText.py",
            imagePath
        );
    }
}
