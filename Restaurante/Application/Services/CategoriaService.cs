using Mapster;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;
using Restaurante.Domain.Entities;
using Restaurante.Domain.Interfaces;
using Restaurante.Domain.Exceptions;

namespace Restaurante.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repo;

    public CategoriaService(ICategoriaRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CategoriaDTO>> ObterTodasAsync(string? busca)
    {
        var categorias = await _repo.ObterTodasAsync();

        if (!string.IsNullOrWhiteSpace(busca))
            categorias = categorias.Where(c => c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase));

        return categorias.Adapt<IEnumerable<CategoriaDTO>>();
    }

    public async Task<CategoriaDTO?> ObterPorIdAsync(Guid id)
    {
        var categoria = await _repo.ObterPorIdAsync(id);
        return categoria?.Adapt<CategoriaDTO>();
    }

    public async Task AdicionarAsync(CategoriaCreateDTO dto)
    {
        var existe = (await _repo.ObterTodasAsync())
            .Any(c => c.Nome.ToLower() == dto.Nome.ToLower());

        if (existe)
            throw new DomainException("Já existe uma categoria com esse nome.");

        var categoria = new Categoria(dto.Nome);

        await _repo.AdicionarAsync(categoria);
    }

    public async Task AtualizarAsync(CategoriaUpdateDTO dto)
    {
        var categoria = await _repo.ObterPorIdAsync(dto.Id)
            ?? throw new DomainException("Categoria não encontrada.");

        categoria.AtualizarNome(dto.Nome);
        await _repo.AtualizarAsync(categoria);
    }

    public async Task RemoverAsync(Guid id)
    {
        await _repo.RemoverAsync(id);
    }
}
