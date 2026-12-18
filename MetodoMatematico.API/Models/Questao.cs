
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Questao
    {
        public int Id { get; set; }

        [Required]
        public string Enunciado { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Dificuldade { get; set; } = "Fácil";

        [Required]
        public int SimuladoId { get; set; }

        public Simulado? Simulado { get; set; }

        public ICollection<Alternativa> Alternativas { get; set; } = new List<Alternativa>();
    }
}
