using System.ComponentModel.DataAnnotations;
using Restaurante.Application.Validations;

namespace Restaurante.Application.DTOs;

public class PratoUpdateDTO
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; }

    [PrecoMinimo(1)]
    public decimal Preco { get; set; }

    [Required]
    public Guid CategoriaId { get; set; }
}
