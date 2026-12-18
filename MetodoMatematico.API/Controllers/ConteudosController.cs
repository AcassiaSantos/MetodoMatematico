
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Services;
using System.Security.Claims;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConteudosController : ControllerBase
    {
        private readonly ConteudoService _conteudoService;

        public ConteudosController(ConteudoService conteudoService)
        {
            _conteudoService = conteudoService;
        }

        // CADASTRAR CONTEÚDO - SOMENTE MONITOR
        [Authorize(Roles = "Monitor")]
        [HttpPost]
        public async Task<IActionResult> Criar(
            [FromBody] ConteudoCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var monitorId))
                return Unauthorized();

            try
            {
                dto.MonitorId = monitorId;

                var conteudo = await _conteudoService.CriarAsync(dto);

                if (conteudo == null)
                    return NotFound("Monitor não encontrado.");

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = conteudo.Id },
                    conteudo
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR CONTEÚDOS PUBLICADOS
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var conteudos = await _conteudoService.ListarAsync();
            return Ok(conteudos);
        }

        // BUSCAR CONTEÚDO PELO ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var conteudo =
                await _conteudoService.ConsultarPorIdAsync(id);

            if (conteudo == null)
                return NotFound("Conteúdo não encontrado.");

            return Ok(conteudo);
        }
    }
}
