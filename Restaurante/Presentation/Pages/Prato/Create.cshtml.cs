using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Restaurante.Application.DTOs;
using Restaurante.Application.Interfaces;

namespace Restaurante.Presentation.Pages.Prato;

public class CreateModel : PageModel
{
    private readonly IPratoService _service;

    [BindProperty]
    public PratoCreateDTO Prato { get; set; } = new();

    public CreateModel(IPratoService service)
    {
        _service = service;
    }

    public void OnGet(Guid categoriaId)
    {
        Prato.CategoriaId = categoriaId;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _service.AdicionarAsync(Prato);
        return RedirectToPage("Index", new { categoriaId = Prato.CategoriaId });
    }
}
