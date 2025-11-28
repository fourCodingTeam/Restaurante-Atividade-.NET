using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.Interfaces;
using Restaurante.Application.DTOs;

namespace Restaurante.Presentation.Pages.Categoria;

public class IndexModel : PageModel
{
    private readonly ICategoriaService _service;

    public IEnumerable<CategoriaDTO> Categorias { get; set; } = new List<CategoriaDTO>();

    public IndexModel(ICategoriaService service)
    {
        _service = service;
    }

    public async Task OnGetAsync(string? search)
    {
        Categorias = await _service.ObterTodasAsync(search);
    }
}
