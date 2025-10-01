using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Pacotes
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public CreateModel(AppDbContext db) => _db = db;

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = new();

        public void OnGet()
        {
            if (PacoteTuristico.DataInicio == default)
                PacoteTuristico.DataInicio = DateTime.Today.AddDays(30);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(PacoteTuristico.Titulo) || PacoteTuristico.Titulo.Length < 3)
                ModelState.AddModelError("PacoteTuristico.Titulo", "O título deve ter pelo menos 3 caracteres.");

            if (PacoteTuristico.CapacidadeMaxima < 1)
                ModelState.AddModelError("PacoteTuristico.CapacidadeMaxima", "A capacidade deve ser de pelo menos 1.");

            if (PacoteTuristico.Preco <= 0)
                ModelState.AddModelError("PacoteTuristico.Preco", "O preço deve ser maior que zero.");

            if (PacoteTuristico.DataInicio <= DateTime.Today)
                ModelState.AddModelError("PacoteTuristico.DataInicio", "A data deve ser futura.");

            if (!ModelState.IsValid)
                return Page();

            _db.Pacotes.Add(PacoteTuristico);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Clientes/Index");
        }
    }
}