using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Clientes
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }
        
        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();
            
            var cliente = await _context.Clientes
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null || cliente.IsDeleted)
                return RedirectToPage("./Index");

            Cliente = cliente;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null)
                return RedirectToPage("./Index");
            
            cliente.IsDeleted = true;
            cliente.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}