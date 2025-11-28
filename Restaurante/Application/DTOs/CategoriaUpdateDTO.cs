using System.ComponentModel.DataAnnotations;

namespace Restaurante.Application.DTOs;

public class CategoriaUpdateDTO
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; }
}
