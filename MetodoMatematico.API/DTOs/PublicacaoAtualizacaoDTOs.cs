using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class ConteudoAtualizacaoDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Texto { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Materia { get; set; }

        [MaxLength(100)]
        public string? Assunto { get; set; }
    }

    public class VideoAulaAtualizacaoDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Materia { get; set; }

        [MaxLength(100)]
        public string? Assunto { get; set; }
    }

    public class SimuladoAtualizacaoDTO
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [MaxLength(100)]
        public string? Materia { get; set; }

        [Range(1, 180)]
        public int TempoMinutos { get; set; }
    }

    public class PublicacaoStatusDTO
    {
        public bool Publicado { get; set; }
    }
}
