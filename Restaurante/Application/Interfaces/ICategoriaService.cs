using Restaurante.Application.DTOs;

namespace Restaurante.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaDTO>> ObterTodasAsync(string? busca);
    Task<CategoriaDTO?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(CategoriaCreateDTO dto);
    Task AtualizarAsync(CategoriaUpdateDTO dto);
    Task RemoverAsync(Guid id);
}
