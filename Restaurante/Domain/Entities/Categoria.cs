using Restaurante.Domain.Exceptions;

namespace Restaurante.Domain.Entities;

public class Categoria
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }

    // Relacionamento 1:N
    private readonly List<Prato> _pratos = new();
    public IReadOnlyCollection<Prato> Pratos => _pratos.AsReadOnly();

    protected Categoria() { } // EF Core

    public Categoria(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome da categoria é obrigatório.");

        Id = Guid.NewGuid();
        Nome = nome.Trim();
    }

    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome inválido.");

        Nome = nome.Trim();
    }

    public void AdicionarPrato(Prato prato)
    {
        if (prato == null)
            throw new DomainException("Prato inválido.");

        _pratos.Add(prato);
    }
}
