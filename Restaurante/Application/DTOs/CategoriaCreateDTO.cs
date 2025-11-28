using System.ComponentModel.DataAnnotations;

namespace Restaurante.Application.DTOs;

public class CategoriaCreateDTO
{
    [Required]
    [MaxLength(100)]
    public string Nome { get; set; }
}
