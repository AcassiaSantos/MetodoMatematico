using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class ModeracaoDTO
    {
        [Required]
        [MaxLength(500)]
        public string Motivo { get; set; } = string.Empty;
    }
}