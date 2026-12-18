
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
                .AnyAsync(m => m.Id == dto.MonitorId);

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
    }
}
