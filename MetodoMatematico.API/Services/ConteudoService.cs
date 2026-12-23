
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class ConteudoService
    {
        private readonly AppDbContext _context;

        public ConteudoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ConteudoRespostaDTO?> CriarAsync(
            ConteudoCadastroDTO dto)
        {
            var monitorExiste = await _context.Monitores
                .AnyAsync(m => m.Id == dto.MonitorId && m.Ativo);

            if (!monitorExiste)
                return null;

            var conteudo = new Conteudo
            {
                Titulo = dto.Titulo,
                Texto = dto.Texto,
                Materia = dto.Materia,
                Assunto = dto.Assunto,
                MonitorId = dto.MonitorId
            };

            _context.Conteudos.Add(conteudo);
            await _context.SaveChangesAsync();

            return await ConsultarPorIdAsync(conteudo.Id);
        }

        public async Task<List<ConteudoRespostaDTO>> ListarAsync()
        {
            return await _context.Conteudos
                .Where(c => c.Publicado)
                .Select(c => new ConteudoRespostaDTO
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Texto = c.Texto,
                    Materia = c.Materia,
                    Assunto = c.Assunto,
                    DataPublicacao = c.DataPublicacao,
                    NomeMonitor = c.Monitor!.Nome
                })
                .ToListAsync();
        }

        public async Task<ConteudoRespostaDTO?> ConsultarPorIdAsync(int id)
        {
            return await _context.Conteudos
                .Where(c => c.Id == id && c.Publicado)
                .Select(c => new ConteudoRespostaDTO
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Texto = c.Texto,
                    Materia = c.Materia,
                    Assunto = c.Assunto,
                    DataPublicacao = c.DataPublicacao,
                    NomeMonitor = c.Monitor!.Nome
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<object>> ListarDoMonitorAsync(int monitorId)
        {
            return await _context.Conteudos
                .AsNoTracking()
                .Where(c => c.MonitorId == monitorId)
                .OrderByDescending(c => c.DataPublicacao)
                .Select(c => (object)new
                {
                    c.Id,
                    c.Titulo,
                    c.Texto,
                    c.Materia,
                    c.Assunto,
                    c.DataPublicacao,
                    c.Publicado
                })
                .ToListAsync();
        }

        public async Task<bool> AtualizarAsync(
            int id, int monitorId, ConteudoAtualizacaoDTO dto)
        {
            var conteudo = await _context.Conteudos
                .FirstOrDefaultAsync(c => c.Id == id && c.MonitorId == monitorId);

            if (conteudo == null)
                return false;

            conteudo.Titulo = dto.Titulo;
            conteudo.Texto = dto.Texto;
            conteudo.Materia = dto.Materia;
            conteudo.Assunto = dto.Assunto;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> OcultarAsync(int id, int monitorId)
        {
            var conteudo = await _context.Conteudos
                .FirstOrDefaultAsync(c => c.Id == id && c.MonitorId == monitorId);

            if (conteudo == null)
                return false;

            conteudo.Publicado = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
