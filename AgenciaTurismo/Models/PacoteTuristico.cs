using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "A data de início é obrigatória.")]
        public DateTime DataInicio { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A capacidade deve ser pelo menos 1.")]
        public int CapacidadeMaxima { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        public List<Destino> Destinos { get; set; } = new();
        public List<Reserva> Reservas { get; set; } = new();

        // soft delete (já existente se você usa)
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}