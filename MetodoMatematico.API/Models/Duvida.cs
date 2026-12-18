
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Duvida
    {
        public int Id { get; set; }

        [Required]
        public string Pergunta { get; set; } = string.Empty;

        public DateTime DataEnvio { get; set; } = DateTime.UtcNow;

        public bool Respondida { get; set; } = false;

        [Required]
        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }

        public ICollection<RespostaDuvida> Respostas { get; set; } = new List<RespostaDuvida>();
    }
}
