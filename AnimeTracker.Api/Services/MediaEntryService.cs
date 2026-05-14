using AnimeTracker.Api.Data;
using AnimeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AnimeTracker.Api.Services;

public class MediaEntryService(TrackerContext context, AnimeSearchService searchService)
{
    public async Task<List<AniListResult>?> SearchAnimeAsync(string title)
    {
        string jsonResponse = await searchService.GetAnimeFromPythonAsync(title);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var results = JsonSerializer.Deserialize<List<AniListResult>>(jsonResponse, options);

        return results;
    }

    public async Task<MediaEntry?> SaveAnimeAsync(AniListResult topResult)
    {
        // --- Validation ---
        var resolvedTitle = topResult.Title.English ?? topResult.Title.Romaji;
        if (string.IsNullOrWhiteSpace(resolvedTitle))
        {
             throw new ArgumentException("The retrieved anime must have a valid English or Romaji title.");
        }

        // --- Check for Existing Entry ---
        bool exists = await context.MediaEntries.AnyAsync(e => e.Id == topResult.Id);
        if (exists)
        {
             return await context.MediaEntries.FindAsync(topResult.Id);
        }

        // --- Status Resolution (No Magic Numbers) ---
        var planToWatchStatus = await context.MediaStatuses
            .FirstOrDefaultAsync(s => s.Name == "Plan to Watch");

        if (planToWatchStatus == null)
        {
            planToWatchStatus = new MediaStatus { Name = "Plan to Watch" };
            context.MediaStatuses.Add(planToWatchStatus);
        }

        // --- Mapping ---
        var newEntry = new MediaEntry
        {
            Id = topResult.Id,
            Title = resolvedTitle,
            Description = topResult.Description,
            Status = planToWatchStatus, 
            MediaType = "ANIME"
        };

        context.MediaEntries.Add(newEntry);
        await context.SaveChangesAsync();

        return newEntry;
    }
}
