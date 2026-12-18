
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class JogoService
    {
        private readonly AppDbContext _context;

        public JogoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoJogo?> RegistrarResultadoAsync(
            ResultadoJogoCadastroDTO dto)
        {
            var alunoExiste = await _context.Alunos
                .AnyAsync(a => a.Id == dto.AlunoId && a.Ativo);

            if (!alunoExiste)
                return null;

            if (dto.Acertos < 0 || dto.Erros < 0)
                throw new ArgumentException(
                    "Acertos e erros não podem ser negativos."
                );

            if (dto.Acertos + dto.Erros <= 0)
                throw new ArgumentException(
                    "A partida deve possuir pelo menos uma resposta."
                );

            if (dto.Pontuacao < 0)
                throw new ArgumentException(
                    "A pontuação não pode ser negativa."
                );

            var resultado = new ResultadoJogo
            {
                AlunoId = dto.AlunoId,
                Pontuacao = dto.Pontuacao,
                Acertos = dto.Acertos,
                Erros = dto.Erros,
                Nivel = dto.Nivel
            };

            _context.ResultadosJogo.Add(resultado);
            await _context.SaveChangesAsync();

            return resultado;
        }

        public async Task<List<object>> HistoricoAsync(int alunoId)
        {
            return await _context.ResultadosJogo
                .AsNoTracking()
                .Where(r => r.AlunoId == alunoId)
                .OrderByDescending(r => r.DataPartida)
                .Select(r => (object)new
                {
                    r.Id,
                    r.Pontuacao,
                    r.Acertos,
                    r.Erros,
                    r.Nivel,
                    r.DataPartida,
                    r.AlunoId,

                    Aluno = r.Aluno == null ? null : new
                    {
                        r.Aluno.Id,
                        r.Aluno.Nome
                    }
                })
                .ToListAsync();
        }
    }
}
