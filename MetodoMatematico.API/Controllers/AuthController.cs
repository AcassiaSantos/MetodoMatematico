
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;
using MetodoMatematico.API.Services;
using MonitorModel = MetodoMatematico.API.Models.Monitor;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        private readonly PasswordHasher<Aluno> _alunoHasher = new();
        private readonly PasswordHasher<MonitorModel> _monitorHasher = new();

        public AuthController(
            AppDbContext context,
            TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // CADASTRO DE ALUNO
        [HttpPost("cadastro-aluno")]
        public async Task<IActionResult> CadastroAluno(AlunoCadastroDTO dto)
        {
            if (!dto.AceitouTermos)
                return BadRequest("É necessário aceitar os termos.");

            if (await _context.Alunos.AnyAsync(a => a.Email == dto.Email))
                return Conflict("Este e-mail já está cadastrado como aluno.");

            var aluno = new Aluno
            {
                Nome = dto.Nome,
                Email = dto.Email,
                AceitouTermos = dto.AceitouTermos,
                Ativo = true
            };

            aluno.SenhaHash = _alunoHasher.HashPassword(aluno, dto.Senha);

            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = "Aluno cadastrado com sucesso!"
            });
        }

        // CADASTRO DE MONITOR
        [HttpPost("cadastro-monitor")]
        public async Task<IActionResult> CadastroMonitor(MonitorCadastroDTO dto)
        {
            if (!dto.AceitouTermos)
                return BadRequest("É necessário aceitar os termos.");

            if (await _context.Monitores.AnyAsync(m => m.Email == dto.Email))
                return Conflict("Este e-mail já está cadastrado como monitor.");

            var monitor = new MonitorModel
            {
                Nome = dto.Nome,
                Celular = dto.Celular,
                Email = dto.Email,
                AceitouTermos = dto.AceitouTermos,
                Ativo = true
            };

            monitor.SenhaHash = _monitorHasher.HashPassword(monitor, dto.Senha);

            _context.Monitores.Add(monitor);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = "Monitor cadastrado com sucesso!"
            });
        }

        // LOGIN DE ALUNO
        [HttpPost("login-aluno")]
        public async Task<IActionResult> LoginAluno(LoginDTO dto)
        {
            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a => a.Email == dto.Email);

            if (aluno == null)
                return Unauthorized("E-mail ou senha inválidos.");

            if (!aluno.Ativo)
                return Unauthorized("Sua conta está suspensa. Entre em contato com o administrador.");

            var resultado = _alunoHasher.VerifyHashedPassword(
                aluno,
                aluno.SenhaHash,
                dto.Senha
            );

            if (resultado == PasswordVerificationResult.Failed)
                return Unauthorized("E-mail ou senha inválidos.");

            var token = _tokenService.GerarToken(
                aluno.Id,
                aluno.Nome,
                aluno.Email,
                "Aluno"
            );

            return Ok(new LoginRespostaDTO
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Email = aluno.Email,
                Perfil = "Aluno",
                Token = token
            });
        }

        // LOGIN DE MONITOR
        [HttpPost("login-monitor")]
        public async Task<IActionResult> LoginMonitor(LoginDTO dto)
        {
            var monitor = await _context.Monitores
                .FirstOrDefaultAsync(m => m.Email == dto.Email);

            if (monitor == null)
                return Unauthorized("E-mail ou senha inválidos.");

            if (!monitor.Ativo)
                return Unauthorized("Sua conta está suspensa. Entre em contato com o administrador.");

            var resultado = _monitorHasher.VerifyHashedPassword(
                monitor,
                monitor.SenhaHash,
                dto.Senha
            );

            if (resultado == PasswordVerificationResult.Failed)
                return Unauthorized("E-mail ou senha inválidos.");

            var token = _tokenService.GerarToken(
                monitor.Id,
                monitor.Nome,
                monitor.Email,
                "Monitor"
            );

            return Ok(new LoginRespostaDTO
            {
                Id = monitor.Id,
                Nome = monitor.Nome,
                Email = monitor.Email,
                Perfil = "Monitor",
                Token = token
            });
        }
    }
}
