
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.DTOs;
using MetodoMatematico.API.Models;
using MetodoMatematico.API.Services;

namespace MetodoMatematico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminAuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;
        private readonly PasswordHasher<Administrador> _hasher;

        public AdminAuthController(
            AppDbContext context,
            TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
            _hasher = new PasswordHasher<Administrador>();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDTO dto)
        {
            var administrador = _context.Administradores
                .FirstOrDefault(a => a.Email == dto.Email);

            if (administrador == null || !administrador.Ativo)
            {
                return Unauthorized(new
                {
                    mensagem = "Administrador não encontrado ou inativo."
                });
            }

            var resultado = _hasher.VerifyHashedPassword(
                administrador,
                administrador.SenhaHash,
                dto.Senha
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    mensagem = "E-mail ou senha incorretos."
                });
            }

            var token = _tokenService.GerarToken(
                administrador.Id,
                administrador.Nome,
                administrador.Email,
                "Administrador"
            );

            return Ok(new
            {
                id = administrador.Id,
                nome = administrador.Nome,
                email = administrador.Email,
                perfil = "Administrador",
                token = token
            });
        }
    }
}
