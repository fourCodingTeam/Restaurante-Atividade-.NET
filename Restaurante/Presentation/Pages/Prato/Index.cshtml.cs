using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Prato;

public class IndexModel : PageModel
{
    private readonly IPratoService _pratoService;
    private readonly ICategoriaService _categoriaService;

    public IEnumerable<PratoDTO> Pratos { get; set; } = new List<PratoDTO>();
    public string CategoriaNome { get; set; } = string.Empty;
    public Guid CategoriaId { get; set; }

    public IndexModel(IPratoService pratoService, ICategoriaService categoriaService)
    {
        _pratoService = pratoService;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> OnGetAsync(Guid categoriaId, string? busca)
    {
        CategoriaId = categoriaId;

        var categoria = await _categoriaService.ObterPorIdAsync(categoriaId);
        if (categoria == null)
            return NotFound();

        CategoriaNome = categoria.Nome;

        Pratos = await _pratoService.ObterPorCategoriaAsync(categoriaId, busca);

        return Page();
    }

}
