using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Categoria;

public class EditModel : PageModel
{
    private readonly ICategoriaService _service;

    [BindProperty]
    public CategoriaUpdateDTO Categoria { get; set; } = new();

    public EditModel(ICategoriaService service)
    {
        _service = service;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var categoria = await _service.ObterPorIdAsync(id);
        if (categoria == null)
            return NotFound();

        Categoria.Id = categoria.Id;
        Categoria.Nome = categoria.Nome;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _service.AtualizarAsync(Categoria);

        return RedirectToPage("Index");
    }
}
