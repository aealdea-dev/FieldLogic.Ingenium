using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace AnimeTracker.Api.Services;

public class AnimeSearchService
{
    private readonly string _pythonPath;

    // IOptions is injected by the DI container, providing access to our configured settings.
    public AnimeSearchService(IOptions<AnimeSearchSettings> options)
    {
        // We extract the value and store it in a private readonly field.
        // The ?? "python" ensures a fallback exists if the config is somehow missing.
        _pythonPath = options.Value.PythonPath ?? "python";
    }

    public async Task<string> GetAnimeFromPythonAsync(string title)
    {
        string scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "Services", "anilist_search.py");

        var start = new ProcessStartInfo
        {
            FileName = _pythonPath,
            Arguments = $"\"{scriptPath}\" \"{title}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        
        using var process = Process.Start(start);
        if (process == null) return "[]";
        
        string jsonResult = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();

        if (!string.IsNullOrEmpty(error))
        {
            Console.WriteLine($"Python error: {error}");
        }

        return jsonResult;
    }
}
