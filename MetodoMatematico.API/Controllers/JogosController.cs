
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Services;
using System.Security.Claims;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogosController : ControllerBase
    {
        private readonly JogoService _jogoService;

        public JogosController(JogoService jogoService)
        {
            _jogoService = jogoService;
        }

        // REGISTRAR RESULTADO - SOMENTE ALUNO
        [Authorize(Roles = "Aluno")]
        [HttpPost]
        public async Task<IActionResult> RegistrarResultado(
            [FromBody] ResultadoJogoCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var alunoId))
                return Unauthorized();

            try
            {
                dto.AlunoId = alunoId;

                var resultado =
                    await _jogoService.RegistrarResultadoAsync(dto);

                if (resultado == null)
                    return NotFound("Aluno não encontrado.");

                return Ok(new
                {
                    mensagem = "Resultado registrado com sucesso!",
                    resultado.Id,
                    resultado.Pontuacao,
                    resultado.Acertos,
                    resultado.Erros,
                    resultado.Nivel
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // CONSULTAR HISTÓRICO - SOMENTE O PRÓPRIO ALUNO
        [Authorize(Roles = "Aluno")]
        [HttpGet("historico/{alunoId}")]
        public async Task<IActionResult> Historico(int alunoId)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var idAutenticado))
                return Unauthorized();

            if (alunoId != idAutenticado)
                return Forbid();

            var historico =
                await _jogoService.HistoricoAsync(idAutenticado);

            return Ok(historico);
        }
    }
}
