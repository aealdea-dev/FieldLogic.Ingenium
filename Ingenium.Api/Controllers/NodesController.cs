using Ingenium.Core.Interfaces;
using Ingenium.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Pgvector;

namespace Ingenium.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NodeController(INodeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IntelligenceNode>>> GetNodes()
    {
        var nodes = await repository.GetAllAsync();
        return Ok(nodes);
    }

    [HttpPost]
    public async Task<ActionResult<IntelligenceNode>> CreateNode([FromBody] IntelligenceNode node)
    {
        // Initializing an empty vector if one isn't provided
        node.Embedding ??= new Vector(new float[1536]);

        await repository.AddAsync(node);
        return CreatedAtAction(nameof(GetNodes), new { id = node.Id }, node);
    }
}
