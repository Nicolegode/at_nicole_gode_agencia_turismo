using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages.Reservas
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public CreateModel(AppDbContext db) => _db = db;

        [BindProperty]
        public Reserva Reserva { get; set; } = new();

        public SelectList ClientesSelect { get; private set; } = default!;
        public SelectList PacotesSelect { get; private set; } = default!;

        public async Task OnGet()
        {
            await LoadSelects();
            Reserva.DataReserva = DateTime.Today;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadSelects(Reserva.ClienteId, Reserva.PacoteTuristicoId);

            var pacote = await _db.Pacotes
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == Reserva.ClienteId);

            if (pacote == null)
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Pacote inválido.");

            if (cliente == null)
                ModelState.AddModelError("Reserva.ClienteId", "Cliente inválido.");

            if (pacote != null)
            {
                if (pacote.DataInicio <= DateTime.Today)
                    ModelState.AddModelError("Reserva.PacoteTuristicoId", "Só é possível reservar pacotes com data futura.");

                var vagas = pacote.CapacidadeMaxima - (pacote.Reservas?.Count ?? 0);
                if (vagas <= 0)
                    ModelState.AddModelError("Reserva.PacoteTuristicoId", "Pacote esgotado.");

                bool duplicada = await _db.Reservas.AnyAsync(r =>
                    r.ClienteId == Reserva.ClienteId &&
                    r.PacoteTuristicoId == Reserva.PacoteTuristicoId &&
                    r.DataReserva == Reserva.DataReserva);

                if (duplicada)
                    ModelState.AddModelError(string.Empty, "Este cliente já possui reserva para este pacote nesta data.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" | ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return Page();
            }

            try
            {
                _db.Reservas.Add(Reserva);
                await _db.SaveChangesAsync();
                
                MulticastLogger.Log(
                    $"Reserva criada. ClienteId={Reserva.ClienteId}, PacoteId={Reserva.PacoteTuristicoId}, Data={Reserva.DataReserva:yyyy-MM-dd}");

                if (pacote != null)
                {
                    await _db.Entry(pacote).Collection(p => p.Reservas).LoadAsync();
                    Reserva.RaiseCapacityIfNeeded(pacote);
                }

                TempData["Success"] = "Reserva criada com sucesso.";
                return RedirectToPage("/Clientes/Index");
            }
            catch (DbUpdateException ex)
            {
                MulticastLogger.Log($"ERRO ao salvar reserva: {ex.GetType().Name} - {ex.Message}");

                ModelState.AddModelError(string.Empty, "Não foi possível salvar a reserva (possível duplicidade).");
                await LoadSelects(Reserva.ClienteId, Reserva.PacoteTuristicoId);
                return Page();
            }
        }

        private async Task LoadSelects(int? selectedClienteId = null, int? selectedPacoteId = null)
        {
            var clientesQuery = _db.Clientes
                .OrderBy(c => c.Nome)
                .Select(c => new { c.Id, c.Nome });

            var clientes = await clientesQuery.ToListAsync();
            ClientesSelect = new SelectList(clientes, "Id", "Nome", selectedClienteId);

            var pacotesDisponiveisQuery = _db.Pacotes
                .Include(p => p.Reservas)
                .Where(p => p.DataInicio > DateTime.Today &&
                            p.CapacidadeMaxima > (p.Reservas!.Count))
                .OrderBy(p => p.DataInicio)
                .Select(p => new
                {
                    p.Id,
                    Texto = p.Titulo + " — " + p.DataInicio.ToString("dd/MM/yyyy")
                });

            var pacotesDisponiveis = await pacotesDisponiveisQuery.ToListAsync();
            
            if (selectedPacoteId.HasValue && !pacotesDisponiveis.Any(p => p.Id == selectedPacoteId.Value))
            {
                var sel = await _db.Pacotes.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == selectedPacoteId.Value);
                if (sel != null)
                {
                    pacotesDisponiveis.Add(new
                    {
                        Id = sel.Id,
                        Texto = sel.Titulo + " — " + sel.DataInicio.ToString("dd/MM/yyyy")
                    });
                }
            }

            PacotesSelect = new SelectList(pacotesDisponiveis, "Id", "Texto", selectedPacoteId);
        }
    }
}
