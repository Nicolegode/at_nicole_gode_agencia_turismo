using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Pacotes
{
    [Authorize]
    public class PacotesIndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public List<PacoteTuristico> Pacotes { get; set; } = new();
        public PacotesIndexModel(AppDbContext db) => _db = db;

        public async Task OnGet()
        {
            Pacotes = await _db.Pacotes
                .Include(p => p.Destinos)
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();
        }
    }
}