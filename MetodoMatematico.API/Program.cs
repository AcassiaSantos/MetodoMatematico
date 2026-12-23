
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MetodoMatematico.API.Data;
using MetodoMatematico.API.Filters;
using MetodoMatematico.API.Models;
using MetodoMatematico.API.Repositories;
using MetodoMatematico.API.Services;
using System.Security.Claims;
using System.Text;

// PASTA DE ARQUIVOS ESTÁTICOS E VÍDEOS
// Precisa existir antes do CreateBuilder: sem wwwroot, o ASP.NET Core desativa
// os arquivos estáticos até o próximo reinício (ou falha ao iniciar, se a pasta
// existia no último build). O caminho segue as mesmas configurações do host.
var configuracaoHost = new ConfigurationBuilder()
    .AddEnvironmentVariables("DOTNET_")
    .AddEnvironmentVariables("ASPNETCORE_")
    .AddCommandLine(args)
    .Build();

var pastaAplicacao = Path.GetFullPath(
    configuracaoHost[WebHostDefaults.ContentRootKey] ?? Directory.GetCurrentDirectory(),
    AppContext.BaseDirectory);

var pastaWebRoot = Path.Combine(
    pastaAplicacao,
    configuracaoHost[WebHostDefaults.WebRootKey] ?? "wwwroot");

Directory.CreateDirectory(Path.Combine(pastaWebRoot, "videos"));

var builder = WebApplication.CreateBuilder(args);

// CONEXÃO COM MYSQL
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string não configurada. Use User Secrets ou variáveis de ambiente.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));

// PERMITIR ENVIO DE VÍDEOS
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 524288000;
});

// CORS - COMUNICAÇÃO COM ANGULAR
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",
                "http://127.0.0.1:4200",
                "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// REPOSITÓRIOS
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// SERVIÇOS
builder.Services.AddScoped<ConteudoService>();
builder.Services.AddScoped<VideoAulaService>();
builder.Services.AddScoped<SimuladoService>();
builder.Services.AddScoped<QuestaoService>();
builder.Services.AddScoped<DuvidaService>();
builder.Services.AddScoped<JogoService>();
builder.Services.AddScoped<CorrecaoSimuladoService>();
builder.Services.AddScoped<TokenService>();

// CONFIGURAÇÃO JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Chave JWT não configurada.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "Jwt:Issuer e Jwt:Audience precisam estar configurados.");
}

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

        // VERIFICAR SE A CONTA CONTINUA ATIVA
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var usuario = context.Principal;

                var perfil = usuario?.FindFirst(ClaimTypes.Role)?.Value;

                var idUsuario = usuario?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(idUsuario, out int id))
                {
                    context.Fail("Identificação do usuário inválida.");
                    return;
                }

                var db = context.HttpContext.RequestServices
                    .GetRequiredService<AppDbContext>();

                bool ativo;

                switch (perfil)
                {
                    case "Aluno":
                        ativo = await db.Alunos
                            .AnyAsync(a => a.Id == id && a.Ativo);
                        break;

                    case "Monitor":
                        ativo = await db.Monitores
                            .AnyAsync(m => m.Id == id && m.Ativo);
                        break;

                    case "Administrador":
                        ativo = await db.Administradores
                            .AnyAsync(a => a.Id == id && a.Ativo);
                        break;

                    default:
                        context.Fail("Perfil de usuário inválido.");
                        return;
                }

                if (!ativo)
                    context.Fail("Conta suspensa ou desativada.");
            }
        };
    });

// AUTORIZAÇÃO
builder.Services.AddAuthorization();

// RESPOSTAS DE ERRO E CONTROLLERS
builder.Services.AddScoped<ApiErrorResponseFilter>();
builder.Services.AddControllers(options =>
    options.Filters.AddService<ApiErrorResponseFilter>())
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var erros = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(error => error.ErrorMessage));

            return new BadRequestObjectResult(new
            {
                sucesso = false,
                mensagem = "Os dados enviados são inválidos.",
                erros
            });
        };
    });

// OPENAPI
builder.Services.AddOpenApi();

// SWAGGER
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Digite Bearer, espaço e o token JWT.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// CONSTRUÇÃO DA APLICAÇÃO
var app = builder.Build();

// CRIAÇÃO DO PRIMEIRO ADMINISTRADOR
var adminEmail = app.Configuration["Admin:Email"];
var adminNome = app.Configuration["Admin:Nome"];
var adminSenha = app.Configuration["Admin:Senha"];

if (!string.IsNullOrWhiteSpace(adminEmail) &&
    !string.IsNullOrWhiteSpace(adminNome) &&
    !string.IsNullOrWhiteSpace(adminSenha))
{
    await using var scope = app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var emailNormalizado = adminEmail.Trim();
    var administradorExistente = await context.Administradores
        .FirstOrDefaultAsync(a =>
            a.Email.Trim().ToUpper() == emailNormalizado.ToUpper());

    if (administradorExistente == null)
    {
        var administrador = new Administrador
        {
            Nome = adminNome,
            Email = emailNormalizado,
            Ativo = true,
            DataCriacao = DateTime.UtcNow
        };

        var hasher = new PasswordHasher<Administrador>();

        administrador.SenhaHash = hasher.HashPassword(
            administrador,
            adminSenha
        );

        context.Administradores.Add(administrador);

        await context.SaveChangesAsync();

        Console.WriteLine("Administrador inicial criado com sucesso!");
    }
    else
    {
        Console.WriteLine("Administrador inicial já cadastrado.");
    }
}
else
{
    Console.WriteLine(
        "Administrador inicial não configurado. Verifique os User Secrets."
    );
}

// SWAGGER
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

// MIDDLEWARES
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("Angular");

app.UseAuthentication();

app.UseAuthorization();

// ROTAS
app.MapControllers();

app.Run();
