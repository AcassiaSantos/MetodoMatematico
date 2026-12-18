
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class CorrecaoSimuladoService
    {
        private readonly AppDbContext _context;

        public CorrecaoSimuladoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TentativaSimulado?> CorrigirAsync(
            RespostaSimuladoDTO dto)
        {
            // Verifica se o aluno existe
            var alunoExiste = await _context.Alunos
                .AnyAsync(a => a.Id == dto.AlunoId);

            if (!alunoExiste)
                return null;

            // Busca o simulado com suas questões e alternativas
            var simulado = await _context.Simulados
                .Include(s => s.Questoes)
                    .ThenInclude(q => q.Alternativas)
                .FirstOrDefaultAsync(s =>
                    s.Id == dto.SimuladoId && s.Publicado);

            if (simulado == null)
                return null;

            var questoes = simulado.Questoes.ToList();

            if (questoes.Count == 0)
                throw new ArgumentException(
                    "Este simulado ainda não possui questões."
                );

            // Verifica se todas as questões foram respondidas
            if (dto.Respostas.Count != questoes.Count)
                throw new ArgumentException(
                    "É necessário responder todas as questões."
                );

            // Impede respostas duplicadas
            if (dto.Respostas
                .Select(r => r.QuestaoId)
                .Distinct()
                .Count() != dto.Respostas.Count)
            {
                throw new ArgumentException(
                    "Existem respostas duplicadas."
                );
            }

            int acertos = 0;

            foreach (var resposta in dto.Respostas)
            {
                var questao = questoes.FirstOrDefault(q =>
                    q.Id == resposta.QuestaoId);

                if (questao == null)
                    throw new ArgumentException(
                        "Uma questão informada não pertence a este simulado."
                    );

                var alternativa = questao.Alternativas
                    .FirstOrDefault(a => a.Id == resposta.AlternativaId);

                if (alternativa == null)
                    throw new ArgumentException(
                        "Uma alternativa informada não pertence à questão."
                    );

                if (alternativa.Correta)
                    acertos++;
            }

            int erros = questoes.Count - acertos;

            double pontuacao = Math.Round(
                (double)acertos / questoes.Count * 100,
                2
            );

            // Registra o resultado no banco
            var tentativa = new TentativaSimulado
            {
                AlunoId = dto.AlunoId,
                SimuladoId = dto.SimuladoId,
                Acertos = acertos,
                Erros = erros,
                Pontuacao = pontuacao,
                TempoGastoSegundos = dto.TempoGastoSegundos,
                DataRealizacao = DateTime.UtcNow
            };

            _context.TentativasSimulado.Add(tentativa);

            await _context.SaveChangesAsync();

            return tentativa;
        }
    }
}
