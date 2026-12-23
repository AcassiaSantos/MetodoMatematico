
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Services;
using System.Security.Claims;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DuvidasController : ControllerBase
    {
        private readonly DuvidaService _duvidaService;

        public DuvidasController(DuvidaService duvidaService)
        {
            _duvidaService = duvidaService;
        }

        // ENVIAR DÚVIDA - SOMENTE ALUNO
        [Authorize(Roles = "Aluno")]
        [HttpPost]
        public async Task<IActionResult> Criar(
            [FromBody] DuvidaCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var alunoId))
                return Unauthorized();

            try
            {
                dto.AlunoId = alunoId;

                var duvida = await _duvidaService.CriarAsync(dto);

                if (duvida == null)
                    return NotFound("Aluno não encontrado ou inativo.");

                return Ok(new
                {
                    mensagem = "Dúvida enviada com sucesso!",
                    duvida.Id
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR DÚVIDAS - MONITOR E ADMINISTRADOR
        [Authorize(Roles = "Monitor,Administrador")]
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var duvidas = await _duvidaService.ListarAsync();

            return Ok(duvidas);
        }

        [Authorize(Roles = "Aluno")]
        [HttpGet("minhas")]
        public async Task<IActionResult> ListarMinhas()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var alunoId))
                return Unauthorized();

            var duvidas = await _duvidaService.ListarPorAlunoAsync(alunoId);
            return Ok(duvidas);
        }

        // RESPONDER DÚVIDA - SOMENTE MONITOR
        [Authorize(Roles = "Monitor")]
        [HttpPost("{id}/respostas")]
        public async Task<IActionResult> Responder(
            int id,
            [FromBody] RespostaDuvidaCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var monitorId))
                return Unauthorized();

            dto.MonitorId = monitorId;

            var resposta =
                await _duvidaService.ResponderAsync(id, dto);

            if (resposta == null)
                return NotFound(
                    "Dúvida ou monitor não encontrado ou inativo."
                );

            return Ok(new
            {
                mensagem = "Resposta cadastrada com sucesso!",
                resposta.Id
            });
        }
    }
}
