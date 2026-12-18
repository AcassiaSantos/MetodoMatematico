
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Simulado
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [MaxLength(100)]
        public string? Materia { get; set; }

        public int TempoMinutos { get; set; } = 10;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

        public bool Publicado { get; set; } = true;

        [Required]
        public int MonitorId { get; set; }

        public Monitor? Monitor { get; set; }

        public ICollection<Questao> Questoes { get; set; } = new List<Questao>();
    }
}
