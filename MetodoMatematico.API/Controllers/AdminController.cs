
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // LISTAR ALUNOS
        [HttpGet("alunos")]
        public async Task<IActionResult> ListarAlunos()
        {
            var alunos = await _context.Alunos
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    a.Nome,
                    a.Email,
                    a.Ativo,
                    a.DataCadastro,
                    a.MotivoSuspensao,
                    a.DataAlteracaoStatus
                })
                .ToListAsync();

            return Ok(alunos);
        }

        // LISTAR MONITORES
        [HttpGet("monitores")]
        public async Task<IActionResult> ListarMonitores()
        {
            var monitores = await _context.Monitores
                .AsNoTracking()
                .Select(m => new
                {
                    m.Id,
                    m.Nome,
                    m.Email,
                    m.Celular,
                    m.Ativo,
                    m.DataCadastro,
                    m.MotivoSuspensao,
                    m.DataAlteracaoStatus
                })
                .ToListAsync();

            return Ok(monitores);
        }

        // SUSPENDER ALUNO
        [HttpPut("alunos/{id}/suspender")]
        public async Task<IActionResult> SuspenderAluno(
            int id, [FromBody] ModeracaoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Motivo))
                return BadRequest("Informe o motivo da suspensão.");

            var aluno = await _context.Alunos.FindAsync(id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            if (!aluno.Ativo)
                return BadRequest("Este aluno já está suspenso.");

            aluno.Ativo = false;
            aluno.MotivoSuspensao = dto.Motivo.Trim();
            aluno.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Aluno suspenso com sucesso!" });
        }

        // REATIVAR ALUNO
        [HttpPut("alunos/{id}/reativar")]
        public async Task<IActionResult> ReativarAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            if (aluno.Ativo)
                return BadRequest("Este aluno já está ativo.");

            aluno.Ativo = true;
            aluno.MotivoSuspensao = null;
            aluno.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Aluno reativado com sucesso!" });
        }

        // EXCLUIR ALUNO (EXCLUSÃO LÓGICA)
        [HttpDelete("alunos/{id}")]
        public async Task<IActionResult> ExcluirAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            aluno.Ativo = false;
            aluno.MotivoSuspensao = "Perfil excluído pelo administrador.";
            aluno.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = "Perfil do aluno excluído com sucesso."
            });
        }

        // SUSPENDER MONITOR
        [HttpPut("monitores/{id}/suspender")]
        public async Task<IActionResult> SuspenderMonitor(
            int id, [FromBody] ModeracaoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Motivo))
                return BadRequest("Informe o motivo da suspensão.");

            var monitor = await _context.Monitores.FindAsync(id);

            if (monitor == null)
                return NotFound("Monitor não encontrado.");

            if (!monitor.Ativo)
                return BadRequest("Este monitor já está suspenso.");

            monitor.Ativo = false;
            monitor.MotivoSuspensao = dto.Motivo.Trim();
            monitor.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Monitor suspenso com sucesso!" });
        }

        // REATIVAR MONITOR
        [HttpPut("monitores/{id}/reativar")]
        public async Task<IActionResult> ReativarMonitor(int id)
        {
            var monitor = await _context.Monitores.FindAsync(id);

            if (monitor == null)
                return NotFound("Monitor não encontrado.");

            if (monitor.Ativo)
                return BadRequest("Este monitor já está ativo.");

            monitor.Ativo = true;
            monitor.MotivoSuspensao = null;
            monitor.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Monitor reativado com sucesso!" });
        }

        // EXCLUIR MONITOR (EXCLUSÃO LÓGICA)
        [HttpDelete("monitores/{id}")]
        public async Task<IActionResult> ExcluirMonitor(int id)
        {
            var monitor = await _context.Monitores.FindAsync(id);

            if (monitor == null)
                return NotFound("Monitor não encontrado.");

            monitor.Ativo = false;
            monitor.MotivoSuspensao = "Perfil excluído pelo administrador.";
            monitor.DataAlteracaoStatus = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = "Perfil do monitor excluído com sucesso."
            });
        }
    }
}
