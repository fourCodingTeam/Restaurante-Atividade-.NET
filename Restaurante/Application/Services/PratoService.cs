using Mapster;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;
using Restaurante.Domain.Entities;
using Restaurante.Domain.Interfaces;
using Restaurante.Domain.Exceptions;

namespace Restaurante.Application.Services;

public class PratoService : IPratoService
{
    private readonly IPratoRepository _repo;

    public PratoService(IPratoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<PratoDTO>> ObterPorCategoriaAsync(Guid categoriaId, string? busca)
    {
        var pratos = await _repo.ObterTodosPorCategoriaAsync(categoriaId);

        if (!string.IsNullOrWhiteSpace(busca))
            pratos = pratos.Where(p => p.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase));

        return pratos.Adapt<IEnumerable<PratoDTO>>();
    }

    public async Task<PratoDTO?> ObterPorIdAsync(Guid id)
    {
        var prato = await _repo.ObterPorIdAsync(id);
        return prato?.Adapt<PratoDTO>();
    }

    public async Task AdicionarAsync(PratoCreateDTO dto)
    {
        var prato = new Prato(dto.Nome, dto.Preco, dto.CategoriaId);
        await _repo.AdicionarAsync(prato);
    }

    public async Task AtualizarAsync(PratoUpdateDTO dto)
    {
        var prato = await _repo.ObterPorIdAsync(dto.Id)
            ?? throw new DomainException("Prato não encontrado.");

        prato.Atualizar(dto.Nome, dto.Preco);
        await _repo.AtualizarAsync(prato);
    }

    public async Task RemoverAsync(Guid id)
    {
        await _repo.RemoverAsync(id);
    }
}
