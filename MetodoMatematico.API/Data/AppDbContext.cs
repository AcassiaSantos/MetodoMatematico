
using Microsoft.EntityFrameworkCore;
using MetodoMatematico.API.Models;
using MonitorModel = MetodoMatematico.API.Models.Monitor;

namespace MetodoMatematico.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // USUÁRIOS
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<MonitorModel> Monitores { get; set; }
        public DbSet<Administrador> Administradores { get; set; }

        // CONTEÚDOS
        public DbSet<Conteudo> Conteudos { get; set; }
        public DbSet<VideoAula> VideoAulas { get; set; }

        // SIMULADOS
        public DbSet<Simulado> Simulados { get; set; }
        public DbSet<Questao> Questoes { get; set; }
        public DbSet<Alternativa> Alternativas { get; set; }
        public DbSet<TentativaSimulado> TentativasSimulado { get; set; }

        // DÚVIDAS
        public DbSet<Duvida> Duvidas { get; set; }
        public DbSet<RespostaDuvida> RespostasDuvida { get; set; }

        // JOGO
        public DbSet<ResultadoJogo> ResultadosJogo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // E-MAILS ÚNICOS
            modelBuilder.Entity<Aluno>()
                .HasIndex(a => a.Email)
                .IsUnique();

            modelBuilder.Entity<MonitorModel>()
                .HasIndex(m => m.Email)
                .IsUnique();

            modelBuilder.Entity<Administrador>()
                .HasIndex(a => a.Email)
                .IsUnique();

            // CONTEÚDOS E VIDEOAULAS
            modelBuilder.Entity<Conteudo>()
                .HasOne(c => c.Monitor)
                .WithMany()
                .HasForeignKey(c => c.MonitorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VideoAula>()
                .HasOne(v => v.Monitor)
                .WithMany()
                .HasForeignKey(v => v.MonitorId)
                .OnDelete(DeleteBehavior.Restrict);

            // SIMULADOS E QUESTÕES
            modelBuilder.Entity<Simulado>()
                .HasOne(s => s.Monitor)
                .WithMany()
                .HasForeignKey(s => s.MonitorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Questao>()
                .HasOne(q => q.Simulado)
                .WithMany(s => s.Questoes)
                .HasForeignKey(q => q.SimuladoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Alternativa>()
                .HasOne(a => a.Questao)
                .WithMany(q => q.Alternativas)
                .HasForeignKey(a => a.QuestaoId)
                .OnDelete(DeleteBehavior.Cascade);

            // TENTATIVAS DE SIMULADOS
            modelBuilder.Entity<TentativaSimulado>()
                .HasOne(t => t.Aluno)
                .WithMany()
                .HasForeignKey(t => t.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TentativaSimulado>()
                .HasOne(t => t.Simulado)
                .WithMany()
                .HasForeignKey(t => t.SimuladoId)
                .OnDelete(DeleteBehavior.Restrict);

            // DÚVIDAS
            modelBuilder.Entity<Duvida>()
                .HasOne(d => d.Aluno)
                .WithMany()
                .HasForeignKey(d => d.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RespostaDuvida>()
                .HasOne(r => r.Duvida)
                .WithMany(d => d.Respostas)
                .HasForeignKey(r => r.DuvidaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespostaDuvida>()
                .HasOne(r => r.Monitor)
                .WithMany()
                .HasForeignKey(r => r.MonitorId)
                .OnDelete(DeleteBehavior.Restrict);

            // RESULTADOS DO JOGO
            modelBuilder.Entity<ResultadoJogo>()
                .HasOne(r => r.Aluno)
                .WithMany()
                .HasForeignKey(r => r.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
