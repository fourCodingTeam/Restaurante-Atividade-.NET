using Restaurante.Domain.Entities;

namespace Restaurante.Domain.Interfaces;

public interface IPratoRepository
{
    Task<Prato?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Prato>> ObterTodosPorCategoriaAsync(Guid categoriaId);
    Task AdicionarAsync(Prato prato);
    Task AtualizarAsync(Prato prato);
    Task RemoverAsync(Guid id);
}
