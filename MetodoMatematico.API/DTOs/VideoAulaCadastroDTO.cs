using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class VideoAulaCadastroDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public IFormFile? ArquivoVideo { get; set; }

        [MaxLength(100)]
        public string? Materia { get; set; }

        [MaxLength(100)]
        public string? Assunto { get; set; }

        public int MonitorId { get; set; }
    }
}