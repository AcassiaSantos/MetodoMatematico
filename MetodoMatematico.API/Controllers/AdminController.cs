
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

        [HttpGet("conteudos")]
        public async Task<IActionResult> ListarConteudos()
        {
            var conteudos = await _context.Conteudos
                .AsNoTracking()
                .OrderByDescending(c => c.DataPublicacao)
                .Select(c => new
                {
                    c.Id,
                    c.Titulo,
                    c.Texto,
                    c.Materia,
                    c.Assunto,
                    c.DataPublicacao,
                    c.Publicado,
                    c.MonitorId,
                    NomeMonitor = c.Monitor == null ? null : c.Monitor.Nome
                })
                .ToListAsync();

            return Ok(conteudos);
        }

        [HttpPut("conteudos/{id:int}/publicacao")]
        public async Task<IActionResult> ModerarConteudo(
            int id, [FromBody] PublicacaoStatusDTO dto)
        {
            var conteudo = await _context.Conteudos.FindAsync(id);

            if (conteudo == null)
                return NotFound("Conteúdo não encontrado.");

            conteudo.Publicado = dto.Publicado;
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Status do conteúdo atualizado.", conteudo.Id, conteudo.Publicado });
        }

        [HttpGet("videoaulas")]
        public async Task<IActionResult> ListarVideoaulas()
        {
            var videos = await _context.VideoAulas
                .AsNoTracking()
                .OrderByDescending(v => v.DataPublicacao)
                .Select(v => new
                {
                    v.Id,
                    v.Titulo,
                    v.UrlVideo,
                    v.Materia,
                    v.Assunto,
                    v.DataPublicacao,
                    v.Publicado,
                    v.MonitorId,
                    NomeMonitor = v.Monitor == null ? null : v.Monitor.Nome
                })
                .ToListAsync();

            return Ok(videos);
        }

        [HttpPut("videoaulas/{id:int}/publicacao")]
        public async Task<IActionResult> ModerarVideoaula(
            int id, [FromBody] PublicacaoStatusDTO dto)
        {
            var video = await _context.VideoAulas.FindAsync(id);

            if (video == null)
                return NotFound("Videoaula não encontrada.");

            video.Publicado = dto.Publicado;
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Status da videoaula atualizado.", video.Id, video.Publicado });
        }

        [HttpGet("simulados")]
        public async Task<IActionResult> ListarSimulados()
        {
            var simulados = await _context.Simulados
                .AsNoTracking()
                .OrderByDescending(s => s.DataCriacao)
                .Select(s => new
                {
                    s.Id,
                    s.Titulo,
                    s.Descricao,
                    s.Materia,
                    s.TempoMinutos,
                    s.DataCriacao,
                    s.Publicado,
                    s.MonitorId,
                    NomeMonitor = s.Monitor == null ? null : s.Monitor.Nome
                })
                .ToListAsync();

            return Ok(simulados);
        }

        [HttpPut("simulados/{id:int}/publicacao")]
        public async Task<IActionResult> ModerarSimulado(
            int id, [FromBody] PublicacaoStatusDTO dto)
        {
            var simulado = await _context.Simulados.FindAsync(id);

            if (simulado == null)
                return NotFound("Simulado não encontrado.");

            simulado.Publicado = dto.Publicado;
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Status do simulado atualizado.", simulado.Id, simulado.Publicado });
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
