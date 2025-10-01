using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AgenciaTurismo.Models
{
    public sealed class CapacityReachedEventArgs : EventArgs
    {
        public required PacoteTuristico Pacote { get; init; }
        public int TotalReservas { get; init; }
    }

    public class Reserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Selecione um cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        
        [ValidateNever]
        public Cliente? Cliente { get; set; }

        [Required(ErrorMessage = "Selecione um pacote.")]
        [Display(Name = "Pacote Turístico")]
        public int PacoteTuristicoId { get; set; }
        
        [ValidateNever]
        public PacoteTuristico? PacoteTuristico { get; set; }

        [Required(ErrorMessage = "A data da reserva é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data da Reserva")]
        public DateTime DataReserva { get; set; }
        
        public static event EventHandler<CapacityReachedEventArgs>? CapacityReached;

        public static void RaiseCapacityIfNeeded(PacoteTuristico pacote)
        {
            var total = pacote.Reservas?.Count ?? 0;
            if (total >= pacote.CapacidadeMaxima)
            {
                CapacityReached?.Invoke(
                    null,
                    new CapacityReachedEventArgs
                    {
                        Pacote = pacote,
                        TotalReservas = total
                    }
                );
            }
        }
    }
}