
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class DuvidaCadastroDTO
    {
        [Required]
        public string Pergunta { get; set; } = string.Empty;

        [Required]
        public int AlunoId { get; set; }
    }
}
