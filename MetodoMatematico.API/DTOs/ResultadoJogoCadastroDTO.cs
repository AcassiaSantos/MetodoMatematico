
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class ResultadoJogoCadastroDTO
    {
        [Required]
        public int AlunoId { get; set; }

        [Range(0, 10000)]
        public int Pontuacao { get; set; }

        [Range(0, 10000)]
        public int Acertos { get; set; }

        [Range(0, 10000)]
        public int Erros { get; set; }

        [Required]
        [MaxLength(30)]
        public string Nivel { get; set; } = "Fácil";
    }
}
