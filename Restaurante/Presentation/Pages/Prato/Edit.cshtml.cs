using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Prato;

public class EditModel : PageModel
{
    private readonly IPratoService _service;

    [BindProperty]
    public PratoUpdateDTO Prato { get; set; } = new();

    public EditModel(IPratoService service)
    {
        _service = service;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var prato = await _service.ObterPorIdAsync(id);
        if (prato == null)
            return NotFound();

        Prato.Id = prato.Id;
        Prato.Nome = prato.Nome;
        Prato.Preco = prato.Preco;
        Prato.CategoriaId = prato.CategoriaId;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _service.AtualizarAsync(Prato);

        return RedirectToPage("Index", new { categoriaId = Prato.CategoriaId });
    }
}
