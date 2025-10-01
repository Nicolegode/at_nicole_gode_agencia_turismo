using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages.Reservas
{
    [Authorize]
    public class SimularModel : PageModel
    {
        private readonly AppDbContext _db;
        public SimularModel(AppDbContext db) => _db = db;
        
        public Func<int, int, decimal> CalcularTotal { get; } =
            (qtd, precoCentavos) => qtd * (precoCentavos / 100m);
        
        [BindProperty, Required(ErrorMessage = "Selecione um pacote.")]
        public int PacoteTuristicoId { get; set; }

        [BindProperty, Range(1, int.MaxValue, ErrorMessage = "Informe pelo menos 1 participante.")]
        public int Participantes { get; set; } = 1;
        
        public SelectList PacotesSelect { get; private set; } = default!;
        public bool MostrouResultado { get; private set; }
        public string PacoteTitulo { get; private set; } = string.Empty;
        public decimal PrecoUnitario { get; private set; }
        public decimal TotalCalculado { get; private set; }

        public async Task OnGet()
        {
            await LoadPacotes();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadPacotes(PacoteTuristicoId);

            if (!ModelState.IsValid)
                return Page();

            var pacote = await _db.Pacotes
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == PacoteTuristicoId);

            if (pacote is null)
            {
                ModelState.AddModelError(nameof(PacoteTuristicoId), "Pacote inválido.");
                return Page();
            }
            
            int precoEmCentavos = (int)decimal.Round(pacote.Preco * 100m, 0, MidpointRounding.AwayFromZero);
            decimal total = CalcularTotal(Participantes, precoEmCentavos);
            
            PacoteTitulo = pacote.Titulo;
            PrecoUnitario = pacote.Preco;
            TotalCalculado = total;
            MostrouResultado = true;

            return Page();
        }

        private async Task LoadPacotes(int? selectedId = null)
        {
            var lista = await _db.Pacotes
                .Where(p => p.DataInicio > DateTime.Today)
                .OrderBy(p => p.DataInicio)
                .Select(p => new { p.Id, Texto = $"{p.Titulo} — {p.DataInicio:dd/MM/yyyy}" })
                .ToListAsync();

            PacotesSelect = new SelectList(lista, "Id", "Texto", selectedId);
        }
    }
}
