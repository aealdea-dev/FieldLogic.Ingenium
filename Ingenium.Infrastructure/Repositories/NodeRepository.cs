using Ingenium.Core.Interfaces;
using Ingenium.Core.Models;
using Ingenium.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ingenium.Infrastructure.Repositories;

public class NodeRepository(IngeniumDbContext context) : INodeRepository
{
    // Getting a node by Id.
    public async Task<IntelligenceNode?> GetByIdAsync(Guid id)
    {
        return await context.Nodes
            .Include(n => n.Tags)
            .FirstOrDefaultAsync(n => n.Id == id);
        
    }


    public async Task<IEnumerable<IntelligenceNode>> GetAllAsync()
    {
        return await context.Nodes
            .Include(n => n.Tags)
            .ToListAsync();
    }

    public async Task AddAsync(IntelligenceNode node)
    {
        await context.Nodes.AddAsync(node);
        await context.SaveChangesAsync(); 
    }

    public async Task UpdateAsync(IntelligenceNode node)
    {
        context.Nodes.Update(node);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var node = await context.Nodes.FindAsync(id);
        if (node != null)
        {
            context.Nodes.Remove(node);
            await context.SaveChangesAsync();
        }
    }
}