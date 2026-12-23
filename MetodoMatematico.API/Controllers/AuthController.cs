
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
        private readonly PasswordHasher<Administrador> _administradorHasher = new();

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

            var email = dto.Email.Trim();

            if (await _context.Alunos.AnyAsync(a =>
                a.Email.Trim().ToUpper() == email.ToUpper()))
                return Conflict("Este e-mail já está cadastrado como aluno.");

            var aluno = new Aluno
            {
                Nome = dto.Nome,
                Email = email,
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

            var email = dto.Email.Trim();

            if (await _context.Monitores.AnyAsync(m =>
                m.Email.Trim().ToUpper() == email.ToUpper()))
                return Conflict("Este e-mail já está cadastrado como monitor.");

            var monitor = new MonitorModel
            {
                Nome = dto.Nome,
                Celular = dto.Celular,
                Email = email,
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

        // LOGIN GERAL - IDENTIFICA O PERFIL PELO E-MAIL E SENHA
        // O mesmo e-mail pode existir em mais de um perfil; por isso são
        // devolvidas todas as contas ativas em que a senha confere.
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var email = dto.Email.Trim().ToUpper();
            var contas = new List<LoginRespostaDTO>();
            var contaSuspensa = false;

            void Avaliar(
                PasswordVerificationResult resultado,
                bool ativo, int id, string nome, string emailConta, string perfil)
            {
                if (resultado == PasswordVerificationResult.Failed)
                    return;

                if (!ativo)
                {
                    contaSuspensa = true;
                    return;
                }

                contas.Add(new LoginRespostaDTO
                {
                    Id = id,
                    Nome = nome,
                    Email = emailConta,
                    Perfil = perfil,
                    Token = _tokenService.GerarToken(id, nome, emailConta, perfil)
                });
            }

            var administrador = await _context.Administradores
                .FirstOrDefaultAsync(a => a.Email.Trim().ToUpper() == email);

            if (administrador != null)
                Avaliar(
                    _administradorHasher.VerifyHashedPassword(
                        administrador, administrador.SenhaHash, dto.Senha),
                    administrador.Ativo, administrador.Id,
                    administrador.Nome, administrador.Email, "Administrador");

            var monitor = await _context.Monitores
                .FirstOrDefaultAsync(m => m.Email.Trim().ToUpper() == email);

            if (monitor != null)
                Avaliar(
                    _monitorHasher.VerifyHashedPassword(
                        monitor, monitor.SenhaHash, dto.Senha),
                    monitor.Ativo, monitor.Id,
                    monitor.Nome, monitor.Email, "Monitor");

            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a => a.Email.Trim().ToUpper() == email);

            if (aluno != null)
                Avaliar(
                    _alunoHasher.VerifyHashedPassword(
                        aluno, aluno.SenhaHash, dto.Senha),
                    aluno.Ativo, aluno.Id,
                    aluno.Nome, aluno.Email, "Aluno");

            if (contas.Count == 0)
                return Unauthorized(contaSuspensa
                    ? "Sua conta está suspensa. Entre em contato com o administrador."
                    : "E-mail ou senha inválidos.");

            return Ok(new { contas });
        }

        // LOGIN DE ALUNO
        [HttpPost("login-aluno")]
        public async Task<IActionResult> LoginAluno(LoginDTO dto)
        {
            var email = dto.Email.Trim();
            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a =>
                    a.Email.Trim().ToUpper() == email.ToUpper());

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

        // LOGIN DE ADMINISTRADOR
        [HttpPost("login-administrador")]
        public async Task<IActionResult> LoginAdministrador(LoginDTO dto)
        {
            var email = dto.Email.Trim();
            var administrador = await _context.Administradores
                .FirstOrDefaultAsync(a => a.Email.Trim().ToUpper() == email.ToUpper());

            if (administrador == null)
                return Unauthorized("E-mail ou senha inválidos.");

            if (!administrador.Ativo)
                return Unauthorized("Sua conta está suspensa. Entre em contato com o administrador.");

            var resultado = _administradorHasher.VerifyHashedPassword(administrador, administrador.SenhaHash, dto.Senha);

            if (resultado == PasswordVerificationResult.Failed)
                return Unauthorized("E-mail ou senha inválidos.");

            var token = _tokenService.GerarToken(
                administrador.Id,
                administrador.Nome,
                administrador.Email,
                "Administrador"
            );

            return Ok(new LoginRespostaDTO
            {
                Id = administrador.Id,
                Nome = administrador.Nome,
                Email = administrador.Email,
                Perfil = "Administrador",
                Token = token
            });
        }

        // LOGIN DE MONITOR
        [HttpPost("login-monitor")]
        public async Task<IActionResult> LoginMonitor(LoginDTO dto)
        {
            var email = dto.Email.Trim();
            var monitor = await _context.Monitores
                .FirstOrDefaultAsync(m =>
                    m.Email.Trim().ToUpper() == email.ToUpper());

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
