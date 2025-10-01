using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(200, ErrorMessage = "O e-mail pode ter no máximo 200 caracteres.")]
        public string Email { get; set; } = string.Empty;
        
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public List<Reserva> Reservas { get; set; } = new();
    }
}