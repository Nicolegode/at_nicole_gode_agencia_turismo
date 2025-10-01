using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Clientes
{
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismo.AppDbContext _context;

        public IndexModel(AgenciaTurismo.AppDbContext context)
        {
            _context = context;
        }

        public IList<Cliente> Cliente { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Cliente = await _context.Clientes
                .Include(c => c.Reservas)
                .ThenInclude(r => r.PacoteTuristico)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }
    }
}
