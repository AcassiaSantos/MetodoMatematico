
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class MonitorCadastroDTO
    {
        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Celular { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Senha { get; set; } = string.Empty;

        [Required]
        public bool AceitouTermos { get; set; }
    }
}
