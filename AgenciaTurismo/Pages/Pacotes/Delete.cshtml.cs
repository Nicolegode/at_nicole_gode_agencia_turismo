using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Pacotes
{
    [Authorize]
    public class PacotesDeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public PacoteTuristico? Pacote { get; set; }

        public PacotesDeleteModel(AppDbContext db) => _db = db;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Pacote = await _db.Pacotes.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
            if (Pacote == null || Pacote.IsDeleted) return RedirectToPage("Index");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var pacote = await _db.Pacotes.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
            if (pacote == null) return RedirectToPage("Index");

            pacote.IsDeleted = true;
            pacote.DeletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}