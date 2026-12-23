
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class DuvidaService
    {
        private readonly AppDbContext _context;

        public DuvidaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Duvida?> CriarAsync(DuvidaCadastroDTO dto)
        {
            var alunoExiste = await _context.Alunos
                .AnyAsync(a => a.Id == dto.AlunoId && a.Ativo);

            if (!alunoExiste)
                return null;

            var duvida = new Duvida
            {
                Pergunta = dto.Pergunta,
                AlunoId = dto.AlunoId
            };

            _context.Duvidas.Add(duvida);
            await _context.SaveChangesAsync();

            return duvida;
        }

        public async Task<List<object>> ListarAsync()
        {
            return await ProjetarDuvidas(_context.Duvidas)
                .ToListAsync();
        }

        public async Task<List<object>> ListarPorAlunoAsync(int alunoId)
        {
            return await ProjetarDuvidas(_context.Duvidas
                    .Where(d => d.AlunoId == alunoId))
                .ToListAsync();
        }

        private static IQueryable<object> ProjetarDuvidas(
            IQueryable<Duvida> duvidas)
        {
            return duvidas
                .AsNoTracking()
                .OrderByDescending(d => d.DataEnvio)
                .Select(d => (object)new
                {
                    d.Id,
                    d.Pergunta,
                    d.DataEnvio,
                    d.Respondida,
                    d.AlunoId,

                    Aluno = d.Aluno == null ? null : new
                    {
                        d.Aluno.Id,
                        d.Aluno.Nome
                    },

                    Respostas = d.Respostas.Select(r => new
                    {
                        r.Id,
                        r.Texto,
                        r.DataResposta,
                        r.MonitorId,

                        Monitor = r.Monitor == null ? null : new
                        {
                            r.Monitor.Id,
                            r.Monitor.Nome
                        }
                    }).ToList()
                });
        }

        public async Task<RespostaDuvida?> ResponderAsync(
            int duvidaId,
            RespostaDuvidaCadastroDTO dto)
        {
            var duvida = await _context.Duvidas
                .FirstOrDefaultAsync(d => d.Id == duvidaId);

            if (duvida == null)
                return null;

            var monitorExiste = await _context.Monitores
                .AnyAsync(m => m.Id == dto.MonitorId && m.Ativo);

            if (!monitorExiste)
                return null;

            var resposta = new RespostaDuvida
            {
                Texto = dto.Texto,
                DuvidaId = duvidaId,
                MonitorId = dto.MonitorId
            };

            _context.RespostasDuvida.Add(resposta);

            duvida.Respondida = true;

            await _context.SaveChangesAsync();

            return resposta;
        }
    }
}
