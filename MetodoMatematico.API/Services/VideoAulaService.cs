
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;

namespace MetodoMatematico.API.Services
{
    public class VideoAulaService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public VideoAulaService(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<VideoAulaRespostaDTO?> CriarAsync(
            VideoAulaCadastroDTO dto)
        {
            var monitorExiste = await _context.Monitores
                .AnyAsync(m => m.Id == dto.MonitorId);

            if (!monitorExiste)
                return null;

            if (dto.ArquivoVideo == null ||
                dto.ArquivoVideo.Length == 0)
                throw new ArgumentException("Selecione um vídeo.");

            var extensoesPermitidas = new[]
            {
                ".mp4", ".webm", ".mov", ".avi"
            };

            var extensao = Path.GetExtension(dto.ArquivoVideo.FileName)
                .ToLowerInvariant();

            if (!extensoesPermitidas.Contains(extensao))
                throw new ArgumentException(
                    "Formato inválido. Escolha MP4, WEBM, MOV ou AVI.");

            if (dto.ArquivoVideo.Length > 500 * 1024 * 1024)
                throw new ArgumentException(
                    "O vídeo deve ter no máximo 500 MB.");

            var pastaVideos = Path.Combine(
                _environment.WebRootPath ?? Path.Combine(
                    _environment.ContentRootPath, "wwwroot"),
                "videos");

            Directory.CreateDirectory(pastaVideos);

            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminhoArquivo = Path.Combine(
                pastaVideos, nomeArquivo);

            await using (var stream = new FileStream(
                caminhoArquivo, FileMode.Create))
            {
                await dto.ArquivoVideo.CopyToAsync(stream);
            }

            var video = new VideoAula
            {
                Titulo = dto.Titulo,
                UrlVideo = $"/videos/{nomeArquivo}",
                Materia = dto.Materia,
                Assunto = dto.Assunto,
                MonitorId = dto.MonitorId
            };

            try
            {
                _context.VideoAulas.Add(video);
                await _context.SaveChangesAsync();
            }
            catch
            {
                if (File.Exists(caminhoArquivo))
                    File.Delete(caminhoArquivo);

                throw;
            }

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

        public async Task<VideoAulaRespostaDTO?> ConsultarPorIdAsync(
            int id)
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
