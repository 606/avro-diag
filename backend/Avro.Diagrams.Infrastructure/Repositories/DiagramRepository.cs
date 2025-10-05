using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Interfaces;
using Avro.Diagrams.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Avro.Diagrams.Infrastructure.Repositories;

public class DiagramRepository : IDiagramRepository
{
    private readonly ApplicationDbContext _context;

    public DiagramRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Diagram?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Diagrams
            .Include(d => d.Versions)
            .Include(d => d.Comments)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Diagram>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Diagrams
            .Include(d => d.Versions)
            .Include(d => d.Comments)
            .ToListAsync(cancellationToken);
    }

    public async Task<Diagram> AddAsync(Diagram diagram, CancellationToken cancellationToken = default)
    {
        _context.Diagrams.Add(diagram);
        await _context.SaveChangesAsync(cancellationToken);
        return diagram;
    }

    public async Task UpdateAsync(Diagram diagram, CancellationToken cancellationToken = default)
    {
        _context.Diagrams.Update(diagram);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var diagram = await GetByIdAsync(id, cancellationToken);
        if (diagram != null)
        {
            _context.Diagrams.Remove(diagram);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Diagrams.AnyAsync(d => d.Id == id, cancellationToken);
    }
}
