
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class TentativaSimulado
    {
        public int Id { get; set; }

        public int Acertos { get; set; }

        public int Erros { get; set; }

        public double Pontuacao { get; set; }

        public DateTime DataRealizacao { get; set; } = DateTime.UtcNow;

        public int TempoGastoSegundos { get; set; }

        [Required]
        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }

        [Required]
        public int SimuladoId { get; set; }

        public Simulado? Simulado { get; set; }
    }
}
