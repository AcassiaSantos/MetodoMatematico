
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Alternativa
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Texto { get; set; } = string.Empty;

        public bool Correta { get; set; }

        [Required]
        public int QuestaoId { get; set; }

        public Questao? Questao { get; set; }
    }
}
