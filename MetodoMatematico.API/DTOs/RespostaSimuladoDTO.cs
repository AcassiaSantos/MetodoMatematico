
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.DTOs
{
    public class RespostaSimuladoDTO
    {
        [Required]
        public int AlunoId { get; set; }

        [Required]
        public int SimuladoId { get; set; }

        [Range(0, 10800)]
        public int TempoGastoSegundos { get; set; }

        [Required]
        public List<RespostaQuestaoDTO> Respostas { get; set; }
            = new List<RespostaQuestaoDTO>();
    }

    public class RespostaQuestaoDTO
    {
        [Required]
        public int QuestaoId { get; set; }

        [Required]
        public int AlternativaId { get; set; }
    }
}
