
using System.ComponentModel.DataAnnotations;

namespace MetodoMatematico.API.Models
{
    public class RespostaDuvida
    {
        public int Id { get; set; }

        [Required]
        public string Texto { get; set; } = string.Empty;

        public DateTime DataResposta { get; set; } = DateTime.UtcNow;

        [Required]
        public int DuvidaId { get; set; }

        public Duvida? Duvida { get; set; }

        [Required]
        public int MonitorId { get; set; }

        public Monitor? Monitor { get; set; }
    }
}
