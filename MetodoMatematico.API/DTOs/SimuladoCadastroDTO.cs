
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class SimuladoCadastroDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [MaxLength(100)]
        public string? Materia { get; set; }

        [Range(1, 180)]
        public int TempoMinutos { get; set; } = 10;

        [Required]
        public int MonitorId { get; set; }
    }
}
