namespace Restaurante.Application.DTOs;

public class PratoDTO
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public Guid CategoriaId { get; set; }
}
