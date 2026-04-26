using Ingenium.Core.Models;

namespace Ingenium.Core.Interfaces;

public interface INodeRepository
{
    Task<IntelligenceNode?> GetByIdAsync(Guid id);
    Task<IEnumerable<IntelligenceNode>> GetAllAsync();
    Task AddAsync(IntelligenceNode node);
    Task UpdateAsync(IntelligenceNode node);
    Task DeleteAsync(Guid id);
}