
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class QuestaoCadastroDTO
    {
        [Required]
        public string Enunciado { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Dificuldade { get; set; } = "Fácil";

        [Required]
        public int SimuladoId { get; set; }

        [Required]
        [MinLength(2)]
        public List<AlternativaCadastroDTO> Alternativas { get; set; }
            = new List<AlternativaCadastroDTO>();
    }
}
