
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class QuestaoService
    {
        private readonly AppDbContext _context;

        public QuestaoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Questao?> CriarAsync(QuestaoCadastroDTO dto)
        {
            // Verifica se o simulado existe
            var simuladoExiste = await _context.Simulados
                .AnyAsync(s => s.Id == dto.SimuladoId);

            if (!simuladoExiste)
                return null;

            // Exige exatamente uma alternativa correta
            if (dto.Alternativas == null ||
                dto.Alternativas.Count < 2 ||
                dto.Alternativas.Count(a => a.Correta) != 1)
            {
                throw new ArgumentException(
                    "A questão deve possuir pelo menos duas alternativas e exatamente uma correta."
                );
            }

            var questao = new Questao
            {
                Enunciado = dto.Enunciado,
                Dificuldade = dto.Dificuldade,
                SimuladoId = dto.SimuladoId,

                Alternativas = dto.Alternativas.Select(a =>
                    new Alternativa
                    {
                        Texto = a.Texto,
                        Correta = a.Correta
                    }).ToList()
            };

            _context.Questoes.Add(questao);
            await _context.SaveChangesAsync();

            return questao;
        }
    }
}
