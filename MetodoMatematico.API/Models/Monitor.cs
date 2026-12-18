using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Monitor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Celular { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string SenhaHash { get; set; } = string.Empty;

        public bool AceitouTermos { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public bool Ativo { get; set; } = true;

        [MaxLength(500)]
        public string? MotivoSuspensao { get; set; }

        public DateTime? DataAlteracaoStatus { get; set; }
    }
}