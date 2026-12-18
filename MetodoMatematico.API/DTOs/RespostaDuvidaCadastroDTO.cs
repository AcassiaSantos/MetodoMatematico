
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class RespostaDuvidaCadastroDTO
    {
        [Required]
        public string Texto { get; set; } = string.Empty;

        [Required]
        public int MonitorId { get; set; }
    }
}
