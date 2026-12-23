
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Services;
using System.Security.Claims;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimuladosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly SimuladoService _simuladoService;
        private readonly QuestaoService _questaoService;
        private readonly CorrecaoSimuladoService _correcaoService;

        public SimuladosController(
            AppDbContext context,
            SimuladoService simuladoService,
            QuestaoService questaoService,
            CorrecaoSimuladoService correcaoService)
        {
            _context = context;
            _simuladoService = simuladoService;
            _questaoService = questaoService;
            _correcaoService = correcaoService;
        }

        // CADASTRAR SIMULADO - SOMENTE MONITOR
        [Authorize(Roles = "Monitor")]
        [HttpPost]
        public async Task<IActionResult> Criar(
            [FromBody] SimuladoCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var monitorId))
                return Unauthorized();

            try
            {
                dto.MonitorId = monitorId;

                var simulado = await _simuladoService.CriarAsync(dto);

                if (simulado == null)
                    return NotFound("Monitor não encontrado.");

                return Ok(simulado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR SIMULADOS PUBLICADOS
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var simulados = await _simuladoService.ListarAsync();

            return Ok(simulados);
        }

        // CONSULTAR SIMULADO COM QUESTÕES
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var simulado =
                await _simuladoService.ConsultarPorIdAsync(id);

            if (simulado == null)
                return NotFound("Simulado não encontrado.");

            return Ok(simulado);
        }

        [Authorize(Roles = "Monitor")]
        [HttpGet("meus")]
        public async Task<IActionResult> ListarMeus()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            return Ok(await _simuladoService.ListarDoMonitorAsync(monitorId));
        }

        [Authorize(Roles = "Monitor")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id, [FromBody] SimuladoAtualizacaoDTO dto)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            if (!await _simuladoService.AtualizarAsync(id, monitorId, dto))
                return NotFound("Simulado não encontrado ou não pertence a este monitor.");

            return Ok(new { mensagem = "Simulado atualizado com sucesso." });
        }

        [Authorize(Roles = "Monitor")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Ocultar(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var monitorId))
                return Unauthorized();

            if (!await _simuladoService.OcultarAsync(id, monitorId))
                return NotFound("Simulado não encontrado ou não pertence a este monitor.");

            return Ok(new { mensagem = "Simulado ocultado sem excluir os dados ou resultados." });
        }

        [Authorize(Roles = "Aluno")]
        [HttpGet("historico")]
        public async Task<IActionResult> Historico()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var alunoId))
                return Unauthorized();

            var historico = await _simuladoService.HistoricoPorAlunoAsync(alunoId);
            return Ok(historico);
        }

        // ADICIONAR QUESTÃO - SOMENTE O MONITOR DONO DO SIMULADO
        [Authorize(Roles = "Monitor")]
        [HttpPost("questoes")]
        public async Task<IActionResult> AdicionarQuestao(
            [FromBody] QuestaoCadastroDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var monitorId))
                return Unauthorized();

            try
            {
                var simulado = await _context.Simulados
                    .FirstOrDefaultAsync(s =>
                        s.Id == dto.SimuladoId &&
                        s.MonitorId == monitorId);

                if (simulado == null)
                    return NotFound(
                        "Simulado não encontrado ou não pertence a este monitor.");

                var questao = await _questaoService.CriarAsync(dto);

                if (questao == null)
                    return NotFound("Simulado não encontrado.");

                return Ok(new
                {
                    mensagem = "Questão cadastrada com sucesso!",
                    questao.Id
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // CORRIGIR SIMULADO - SOMENTE ALUNO
        [Authorize(Roles = "Aluno")]
        [HttpPost("corrigir")]
        public async Task<IActionResult> Corrigir(
            [FromBody] RespostaSimuladoDTO dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(usuarioId, out var alunoId))
                return Unauthorized();

            try
            {
                // Obtém o aluno autenticado pelo token JWT
                dto.AlunoId = alunoId;

                var resultado =
                    await _correcaoService.CorrigirAsync(dto);

                if (resultado == null)
                    return NotFound(
                        "Aluno ou simulado não encontrado.");

                // Retorna somente os dados do resultado,
                // evitando ciclos entre as entidades relacionadas.
                return Ok(new
                {
                    resultado.Id,
                    resultado.AlunoId,
                    resultado.SimuladoId,
                    resultado.Acertos,
                    resultado.Erros,
                    resultado.Pontuacao,
                    resultado.TempoGastoSegundos,
                    resultado.DataRealizacao
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
