using Microsoft.AspNetCore.Mvc;
using AnimeTracker.Api.Models;
using AnimeTracker.Api.Services;

namespace AnimeTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimeController(MediaEntryService mediaEntryService) : ControllerBase
{
    [HttpGet("search/{title}")]
    public async Task<IActionResult> SearchAsync(string title)
    {
        try
        {
            var results = await mediaEntryService.SearchAnimeAsync(title);

            if (results == null || !results.Any())
            {
                return NotFound("No anime found with that title.");
            }

            return Ok(new { Message = "Found results", Data = results });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An internal server error occurred.");
        }
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveAsync([FromBody] AniListResult selectedAnime)
    {
        try
        {
            var savedEntry = await mediaEntryService.SaveAnimeAsync(selectedAnime);

            return Ok(new { Message = "Saved successfully", Data = savedEntry });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An internal server error occurred.");
        }
    }
}
