
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class VideoAulaService
    {
        private readonly AppDbContext _context;

        public VideoAulaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<VideoAulaRespostaDTO?> CriarAsync(
            VideoAulaCadastroDTO dto)
        {
            var monitorExiste = await _context.Monitores
                .AnyAsync(m => m.Id == dto.MonitorId);

            if (!monitorExiste)
                return null;

            var video = new VideoAula
            {
                Titulo = dto.Titulo,
                UrlVideo = dto.UrlVideo,
                Materia = dto.Materia,
                Assunto = dto.Assunto,
                MonitorId = dto.MonitorId
            };

            _context.VideoAulas.Add(video);
            await _context.SaveChangesAsync();

            return await ConsultarPorIdAsync(video.Id);
        }

        public async Task<List<VideoAulaRespostaDTO>> ListarAsync()
        {
            return await _context.VideoAulas
                .Where(v => v.Publicado)
                .Select(v => new VideoAulaRespostaDTO
                {
                    Id = v.Id,
                    Titulo = v.Titulo,
                    UrlVideo = v.UrlVideo,
                    Materia = v.Materia,
                    Assunto = v.Assunto,
                    DataPublicacao = v.DataPublicacao,
                    NomeMonitor = v.Monitor!.Nome
                })
                .ToListAsync();
        }

        public async Task<VideoAulaRespostaDTO?> ConsultarPorIdAsync(int id)
        {
            return await _context.VideoAulas
                .Where(v => v.Id == id && v.Publicado)
                .Select(v => new VideoAulaRespostaDTO
                {
                    Id = v.Id,
                    Titulo = v.Titulo,
                    UrlVideo = v.UrlVideo,
                    Materia = v.Materia,
                    Assunto = v.Assunto,
                    DataPublicacao = v.DataPublicacao,
                    NomeMonitor = v.Monitor!.Nome
                })
                .FirstOrDefaultAsync();
        }
    }
}
