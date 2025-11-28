using Restaurante.Application.DTOs;

namespace Restaurante.Application.Interfaces;

public interface IPratoService
{
    Task<IEnumerable<PratoDTO>> ObterPorCategoriaAsync(Guid categoriaId, string? busca);
    Task<PratoDTO?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(PratoCreateDTO dto);
    Task AtualizarAsync(PratoUpdateDTO dto);
    Task RemoverAsync(Guid id);
}
