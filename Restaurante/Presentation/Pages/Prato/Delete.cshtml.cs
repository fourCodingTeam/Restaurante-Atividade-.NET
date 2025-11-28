using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Prato;

public class DeleteModel : PageModel
{
    private readonly IPratoService _service;

    public PratoDTO Prato { get; set; } = new();

    public DeleteModel(IPratoService service)
    {
        _service = service;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var prato = await _service.ObterPorIdAsync(id);
        if (prato == null)
            return NotFound();

        Prato = prato;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        var prato = await _service.ObterPorIdAsync(id);
        if (prato != null)
            await _service.RemoverAsync(id);

        return RedirectToPage("Index", new { categoriaId = prato?.CategoriaId });
    }
}
