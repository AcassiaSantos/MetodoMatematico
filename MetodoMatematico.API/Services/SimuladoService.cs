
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
                .AnyAsync(m => m.Id == dto.MonitorId);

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
    }
}
