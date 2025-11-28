using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Categoria;

public class CreateModel : PageModel
{
    private readonly ICategoriaService _service;

    [BindProperty]
    public CategoriaCreateDTO Categoria { get; set; } = new();

    public CreateModel(ICategoriaService service)
    {
        _service = service;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _service.AdicionarAsync(Categoria);
        return RedirectToPage("Index");
    }
}
