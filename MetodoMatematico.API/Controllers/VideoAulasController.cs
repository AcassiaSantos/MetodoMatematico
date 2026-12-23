
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Services;
using System.Security.Claims;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoAulasController : ControllerBase
    {
        private readonly VideoAulaService _videoAulaService;

        public VideoAulasController(VideoAulaService videoAulaService)
        {
            _videoAulaService = videoAulaService;
        }

        // CADASTRAR VIDEOAULA - SOMENTE MONITOR
        [Authorize(Roles = "Monitor")]
        [HttpPost]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public async Task<IActionResult> Criar(
            [FromForm] VideoAulaCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var monitorId))
                return Unauthorized();

            try
            {
                dto.MonitorId = monitorId;

                var video = await _videoAulaService.CriarAsync(dto);

                if (video == null)
                    return NotFound("Monitor não encontrado.");

                return Ok(video);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR VIDEOAULAS PUBLICADAS
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var videos = await _videoAulaService.ListarAsync();
            return Ok(videos);
        }

        [Authorize(Roles = "Monitor")]
        [HttpGet("minhas")]
        public async Task<IActionResult> ListarMinhas()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            return Ok(await _videoAulaService.ListarDoMonitorAsync(monitorId));
        }

        [Authorize(Roles = "Monitor")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id, [FromBody] VideoAulaAtualizacaoDTO dto)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            if (!await _videoAulaService.AtualizarAsync(id, monitorId, dto))
                return NotFound("Videoaula não encontrada ou não pertence a este monitor.");

            return Ok(new { mensagem = "Videoaula atualizada com sucesso." });
        }

        [Authorize(Roles = "Monitor")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Ocultar(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            if (!await _videoAulaService.OcultarAsync(id, monitorId))
                return NotFound("Videoaula não encontrada ou não pertence a este monitor.");

            return Ok(new { mensagem = "Videoaula ocultada sem excluir o arquivo ou os dados." });
        }

        // BUSCAR VIDEOAULA PELO ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var video =
                await _videoAulaService.ConsultarPorIdAsync(id);

            if (video == null)
                return NotFound("Videoaula não encontrada.");

            return Ok(video);
        }
    }
}
