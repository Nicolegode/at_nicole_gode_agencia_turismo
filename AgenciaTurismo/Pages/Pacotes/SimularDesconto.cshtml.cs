using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Pacotes
{
    [Authorize]
    public class SimularDescontoModel : PageModel
    {
        private readonly CalculateDelegate _calc = DiscountCalculator.ApplyTenPercent;

        [BindProperty]
        [Display(Name = "Preço (R$)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um preço válido.")]
        public decimal Preco { get; set; }

        public bool MostrouResultado { get; private set; }
        public decimal PrecoComDesconto { get; private set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();
            
            PrecoComDesconto = _calc(Preco);
            MostrouResultado = true;
            return Page();
        }
    }
}