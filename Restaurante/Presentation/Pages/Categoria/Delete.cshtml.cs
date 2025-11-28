using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Categoria;

public class DeleteModel : PageModel
{
    private readonly ICategoriaService _service;

    public CategoriaDTO Categoria { get; set; } = new();

    public DeleteModel(ICategoriaService service)
    {
        _service = service;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var categoria = await _service.ObterPorIdAsync(id);
        if (categoria == null)
            return NotFound();

        Categoria = categoria;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        await _service.RemoverAsync(id);
        return RedirectToPage("Index");
    }
}
