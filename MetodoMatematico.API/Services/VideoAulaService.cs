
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
                .AnyAsync(m => m.Id == dto.MonitorId && m.Ativo);

            if (!monitorExiste)
                return null;

            var temArquivo = dto.ArquivoVideo != null;
            var temLink = !string.IsNullOrWhiteSpace(dto.UrlVideo);

            if (temArquivo == temLink)
                throw new ArgumentException(temArquivo
                    ? "Envie um arquivo ou informe um link, não os dois."
                    : "Envie um arquivo de vídeo ou informe um link.");

            string urlVideo;
            string? caminhoArquivo = null;

            if (temLink)
            {
                urlVideo = VideoUrlValidador.Normalizar(dto.UrlVideo!);
            }
            else
            {
                (urlVideo, caminhoArquivo) =
                    await SalvarArquivoAsync(dto.ArquivoVideo!);
            }

            var video = new VideoAula
            {
                Titulo = dto.Titulo,
                UrlVideo = urlVideo,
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
                if (caminhoArquivo != null && File.Exists(caminhoArquivo))
                    File.Delete(caminhoArquivo);

                throw;
            }

            return await ConsultarPorIdAsync(video.Id);
        }

        private async Task<(string Url, string Caminho)> SalvarArquivoAsync(
            IFormFile arquivo)
        {
            if (arquivo.Length == 0)
                throw new ArgumentException("Selecione um vídeo.");

            var extensoesPermitidas = new[]
            {
                ".mp4", ".webm", ".mov", ".avi"
            };

            var extensao = Path.GetExtension(arquivo.FileName)
                .ToLowerInvariant();

            if (!extensoesPermitidas.Contains(extensao))
                throw new ArgumentException(
                    "Formato inválido. Escolha MP4, WEBM, MOV ou AVI.");

            if (arquivo.Length > 500 * 1024 * 1024)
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
                await arquivo.CopyToAsync(stream);
            }

            return ($"/videos/{nomeArquivo}", caminhoArquivo);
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

        public async Task<List<object>> ListarDoMonitorAsync(int monitorId)
        {
            return await _context.VideoAulas
                .AsNoTracking()
                .Where(v => v.MonitorId == monitorId)
                .OrderByDescending(v => v.DataPublicacao)
                .Select(v => (object)new
                {
                    v.Id,
                    v.Titulo,
                    v.UrlVideo,
                    v.Materia,
                    v.Assunto,
                    v.DataPublicacao,
                    v.Publicado
                })
                .ToListAsync();
        }

        public async Task<bool> AtualizarAsync(
            int id, int monitorId, VideoAulaAtualizacaoDTO dto)
        {
            var video = await _context.VideoAulas
                .FirstOrDefaultAsync(v => v.Id == id && v.MonitorId == monitorId);

            if (video == null)
                return false;

            video.Titulo = dto.Titulo;
            video.Materia = dto.Materia;
            video.Assunto = dto.Assunto;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> OcultarAsync(int id, int monitorId)
        {
            var video = await _context.VideoAulas
                .FirstOrDefaultAsync(v => v.Id == id && v.MonitorId == monitorId);

            if (video == null)
                return false;

            video.Publicado = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
