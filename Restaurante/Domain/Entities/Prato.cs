using Restaurante.Domain.Exceptions;

namespace Restaurante.Domain.Entities;

public class Prato
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public decimal Preco { get; private set; }

    // FK explícita
    public Guid CategoriaId { get; private set; }

    protected Prato() { }

    public Prato(string nome, decimal preco, Guid categoriaId)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do prato é obrigatório.");

        if (preco <= 0)
            throw new DomainException("O preço deve ser maior que zero.");

        if (categoriaId == Guid.Empty)
            throw new DomainException("Categoria inválida.");

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Preco = preco;
        CategoriaId = categoriaId;
    }

    public void Atualizar(string nome, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome inválido.");

        if (preco <= 0)
            throw new DomainException("Preço inválido.");

        Nome = nome.Trim();
        Preco = preco;
    }
}
