
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class SimuladoService
    {
        private readonly AppDbContext _context;

        public SimuladoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Simulado?> CriarAsync(SimuladoCadastroDTO dto)
        {
            var monitorExiste = await _context.Monitores
                .AnyAsync(m => m.Id == dto.MonitorId && m.Ativo);

            if (!monitorExiste)
                return null;

            var simulado = new Simulado
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                Materia = dto.Materia,
                TempoMinutos = dto.TempoMinutos,
                MonitorId = dto.MonitorId
            };

            _context.Simulados.Add(simulado);
            await _context.SaveChangesAsync();

            return simulado;
        }

        public async Task<List<SimuladoRespostaDTO>> ListarAsync()
        {
            return await _context.Simulados
                .Where(s => s.Publicado)
                .Select(s => new SimuladoRespostaDTO
                {
                    Id = s.Id,
                    Titulo = s.Titulo,
                    Descricao = s.Descricao,
                    Materia = s.Materia,
                    TempoMinutos = s.TempoMinutos
                })
                .ToListAsync();
        }

        public async Task<SimuladoRespostaDTO?> ConsultarPorIdAsync(int id)
        {
            return await _context.Simulados
                .Where(s => s.Id == id && s.Publicado)
                .Select(s => new SimuladoRespostaDTO
                {
                    Id = s.Id,
                    Titulo = s.Titulo,
                    Descricao = s.Descricao,
                    Materia = s.Materia,
                    TempoMinutos = s.TempoMinutos,

                    Questoes = s.Questoes.Select(q => new QuestaoRespostaDTO
                    {
                        Id = q.Id,
                        Enunciado = q.Enunciado,
                        Dificuldade = q.Dificuldade,

                        Alternativas = q.Alternativas.Select(a =>
                            new AlternativaRespostaDTO
                            {
                                Id = a.Id,
                                Texto = a.Texto
                            }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<object>> HistoricoPorAlunoAsync(int alunoId)
        {
            return await _context.TentativasSimulado
                .AsNoTracking()
                .Where(t => t.AlunoId == alunoId)
                .OrderByDescending(t => t.DataRealizacao)
                .Select(t => (object)new
                {
                    t.Id,
                    t.AlunoId,
                    t.SimuladoId,
                    TituloSimulado = t.Simulado == null ? null : t.Simulado.Titulo,
                    t.Acertos,
                    t.Erros,
                    t.Pontuacao,
                    t.TempoGastoSegundos,
                    t.DataRealizacao
                })
                .ToListAsync();
        }

        public async Task<List<object>> ListarDoMonitorAsync(int monitorId)
        {
            return await _context.Simulados
                .AsNoTracking()
                .Where(s => s.MonitorId == monitorId)
                .OrderByDescending(s => s.DataCriacao)
                .Select(s => (object)new
                {
                    s.Id,
                    s.Titulo,
                    s.Descricao,
                    s.Materia,
                    s.TempoMinutos,
                    s.DataCriacao,
                    s.Publicado
                })
                .ToListAsync();
        }

        public async Task<bool> AtualizarAsync(
            int id, int monitorId, SimuladoAtualizacaoDTO dto)
        {
            var simulado = await _context.Simulados
                .FirstOrDefaultAsync(s => s.Id == id && s.MonitorId == monitorId);

            if (simulado == null)
                return false;

            simulado.Titulo = dto.Titulo;
            simulado.Descricao = dto.Descricao;
            simulado.Materia = dto.Materia;
            simulado.TempoMinutos = dto.TempoMinutos;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> OcultarAsync(int id, int monitorId)
        {
            var simulado = await _context.Simulados
                .FirstOrDefaultAsync(s => s.Id == id && s.MonitorId == monitorId);

            if (simulado == null)
                return false;

            simulado.Publicado = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
