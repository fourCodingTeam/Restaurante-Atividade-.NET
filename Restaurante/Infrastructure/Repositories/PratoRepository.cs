using Microsoft.EntityFrameworkCore;
using Restaurante.Domain.Entities;
using Restaurante.Domain.Interfaces;
using Restaurante.Infrastructure.Context;

namespace Restaurante.Infrastructure.Repositories;

public class PratoRepository : IPratoRepository
{
    private readonly RestauranteDbContext _context;

    public PratoRepository(RestauranteDbContext context)
    {
        _context = context;
    }

    public async Task<Prato?> ObterPorIdAsync(Guid id)
    {
        return await _context.Pratos.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Prato>> ObterTodosPorCategoriaAsync(Guid categoriaId)
    {
        return await _context.Pratos
            .Where(p => p.CategoriaId == categoriaId)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Prato prato)
    {
        await _context.Pratos.AddAsync(prato);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Prato prato)
    {
        _context.Pratos.Update(prato);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Guid id)
    {
        var prato = await ObterPorIdAsync(id);
        if (prato != null)
        {
            _context.Pratos.Remove(prato);
            await _context.SaveChangesAsync();
        }
    }
}
