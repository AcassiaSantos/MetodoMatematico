
namespace MetodoMatematico.API.DTOs
{
    public class SimuladoRespostaDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public string? Materia { get; set; }

        public int TempoMinutos { get; set; }

        public List<QuestaoRespostaDTO> Questoes { get; set; }
            = new List<QuestaoRespostaDTO>();
    }

    public class QuestaoRespostaDTO
    {
        public int Id { get; set; }

        public string Enunciado { get; set; } = string.Empty;

        public string Dificuldade { get; set; } = string.Empty;

        public List<AlternativaRespostaDTO> Alternativas { get; set; }
            = new List<AlternativaRespostaDTO>();
    }

    public class AlternativaRespostaDTO
    {
        public int Id { get; set; }

        public string Texto { get; set; } = string.Empty;
    }
}
