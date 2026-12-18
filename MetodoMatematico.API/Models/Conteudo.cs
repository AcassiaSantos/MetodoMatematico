
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class Conteudo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Texto { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Materia { get; set; }

        [MaxLength(100)]
        public string? Assunto { get; set; }

        public DateTime DataPublicacao { get; set; } = DateTime.UtcNow;

        public bool Publicado { get; set; } = true;

        [Required]
        public int MonitorId { get; set; }

        public MetodoMatematico.API.Models.Monitor? Monitor { get; set; }
    }
}
