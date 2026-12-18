
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class ResultadoJogo
    {
        public int Id { get; set; }

        public int Pontuacao { get; set; }

        public int Acertos { get; set; }

        public int Erros { get; set; }

        [MaxLength(30)]
        public string Nivel { get; set; } = "Fácil";

        public DateTime DataPartida { get; set; } = DateTime.UtcNow;

        [Required]
        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }
    }
}
