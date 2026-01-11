using System.Diagnostics;
using ImageBasedBookDetection.Config.AppSettings;

namespace ImageBasedBookDetection.Application;

public static class PythonCliRunner
{
    public static string Run(string scriptName, params string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "python3",
            WorkingDirectory = AppSettings.PythonPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        psi.ArgumentList.Add(scriptName);
        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        using var process = Process.Start(psi)!;

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();

        if (process.ExitCode != 0)
            throw new Exception(error);

        return output.Trim();
    }
}
