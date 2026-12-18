
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class AlternativaCadastroDTO
    {
        [Required]
        public string Texto { get; set; } = string.Empty;

        public bool Correta { get; set; }
    }
}
