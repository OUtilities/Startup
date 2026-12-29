using System.ComponentModel;
using System.Diagnostics;

namespace O.Extensions;

public class AntigravityUtility
{
    public void Run(string[] args, Dictionary<string, string> folderMappings)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: o ag <command>");
            Console.WriteLine("Available commands: " + string.Join(", ", folderMappings.Keys));
            return;
        }

        if (!folderMappings.TryGetValue(args[0], out var folderPath))
        {
            Console.WriteLine($"Unknown command: {args[0]}");
            Console.WriteLine("Available commands: " + string.Join(", ", folderMappings.Keys));
            return;
        }

        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"The folder '{folderPath}' does not exist.");
            return;
        }

        string executablePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs",
            "Antigravity IDE",
            "Antigravity IDE.exe");

        var startInfo = new ProcessStartInfo
        {
            FileName = executablePath,
            UseShellExecute = false
        };
        startInfo.ArgumentList.Add(folderPath);

        try
        {
            Process.Start(startInfo);
        }
        catch (Win32Exception ex)
        {
            Console.WriteLine($"Failed to launch Antigravity from '{executablePath}': {ex.Message}");
        }
    }
}
