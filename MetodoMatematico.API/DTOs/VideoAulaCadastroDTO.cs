
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class VideoAulaCadastroDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [Url]
        [MaxLength(500)]
        public string UrlVideo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Materia { get; set; }

        [MaxLength(100)]
        public string? Assunto { get; set; }

        [Required]
        public int MonitorId { get; set; }
    }
}
