
namespace MetodoMatematico.API.DTOs
{
    public class VideoAulaRespostaDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string UrlVideo { get; set; } = string.Empty;

        public string? Materia { get; set; }

        public string? Assunto { get; set; }

        public DateTime DataPublicacao { get; set; }

        public string NomeMonitor { get; set; } = string.Empty;
    }
}