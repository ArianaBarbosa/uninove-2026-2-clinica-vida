using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVida.Web.Data;

public class ClinicaContext : IdentityDbContext<IdentityUser>
{
    public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options) { }

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Medico> Medicos => Set<Medico>();
    public DbSet<Especialidade> Especialidades => Set<Especialidade>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Medico>()
            .HasOne(m => m.Especialidade)
            .WithMany(e => e.Medicos)
            .HasForeignKey(m => m.EspecialidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Consulta>()
            .HasOne(c => c.Medico)
            .WithMany(m => m.Consultas)
            .HasForeignKey(c => c.MedicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Consulta>()
            .HasOne(c => c.Paciente)
            .WithMany(p => p.Consultas)
            .HasForeignKey(c => c.PacienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Medico>().HasIndex(m => m.Crm).IsUnique();
        builder.Entity<Paciente>().HasIndex(p => p.Cpf).IsUnique();
        builder.Entity<Consulta>()
            .HasIndex(c => new { c.MedicoId, c.Data, c.Horario })
            .IsUnique();

        builder.Entity<Especialidade>().HasData(
            new Especialidade { Id = 1, Nome = "Clínica Geral", Descricao = "Rotina e encaminhamentos" },
            new Especialidade { Id = 2, Nome = "Cardiologia", Descricao = "Coração e circulação" },
            new Especialidade { Id = 3, Nome = "Pediatria", Descricao = "Crianças e adolescentes" },
            new Especialidade { Id = 4, Nome = "Dermatologia", Descricao = "Pele, cabelos e unhas" });

        builder.Entity<Medico>().HasData(
            new Medico { Id = 1, Nome = "Dra. Helena Braga", Crm = "SP-100234", EspecialidadeId = 1 },
            new Medico { Id = 2, Nome = "Dr. Paulo Nakano", Crm = "SP-118907", EspecialidadeId = 2 },
            new Medico { Id = 3, Nome = "Dra. Renata Vasques", Crm = "SP-127450", EspecialidadeId = 3 },
            new Medico { Id = 4, Nome = "Dr. Caio Bertoldi", Crm = "SP-133098", EspecialidadeId = 4 });

        builder.Entity<Paciente>().HasData(
            new Paciente { Id = 1, Nome = "Marina Oliveira", Cpf = "900.000.001-75", DataNascimento = new DateTime(1991, 4, 12), Telefone = "(11) 90000-0001", Email = "marina.oliveira@example.test" },
            new Paciente { Id = 2, Nome = "Rafael Santos", Cpf = "900.000.002-56", DataNascimento = new DateTime(1984, 8, 23), Telefone = "(11) 90000-0002", Email = "rafael.santos@example.test" },
            new Paciente { Id = 3, Nome = "Bianca Almeida", Cpf = "900.000.003-37", DataNascimento = new DateTime(2014, 2, 7), Telefone = "(11) 90000-0003", Email = "bianca.almeida@example.test" },
            new Paciente { Id = 4, Nome = "Lucas Ferreira", Cpf = "900.000.004-18", DataNascimento = new DateTime(1978, 11, 5), Telefone = "(11) 90000-0004", Email = "lucas.ferreira@example.test" },
            new Paciente { Id = 5, Nome = "Camila Costa", Cpf = "900.000.005-07", DataNascimento = new DateTime(1997, 6, 19), Telefone = "(11) 90000-0005", Email = "camila.costa@example.test" });

        builder.Entity<Consulta>().HasData(
            new Consulta { Id = 1, PacienteId = 1, MedicoId = 1, Data = new DateTime(2026, 11, 20), Horario = new TimeSpan(9, 0, 0), Observacoes = "Avaliação clínica anual" },
            new Consulta { Id = 2, PacienteId = 2, MedicoId = 2, Data = new DateTime(2026, 11, 25), Horario = new TimeSpan(10, 30, 0), Observacoes = "Acompanhamento cardiológico" },
            new Consulta { Id = 3, PacienteId = 3, MedicoId = 3, Data = new DateTime(2026, 11, 30), Horario = new TimeSpan(13, 0, 0), Observacoes = "Consulta pediátrica de rotina" },
            new Consulta { Id = 4, PacienteId = 4, MedicoId = 4, Data = new DateTime(2026, 12, 2), Horario = new TimeSpan(14, 0, 0), Observacoes = "Avaliação dermatológica" },
            new Consulta { Id = 5, PacienteId = 5, MedicoId = 1, Data = new DateTime(2026, 12, 3), Horario = new TimeSpan(9, 30, 0), Observacoes = "Primeira consulta" },
            new Consulta { Id = 6, PacienteId = 1, MedicoId = 2, Data = new DateTime(2026, 12, 4), Horario = new TimeSpan(10, 30, 0), Observacoes = "Retorno de acompanhamento" },
            new Consulta { Id = 7, PacienteId = 2, MedicoId = 3, Data = new DateTime(2026, 12, 7), Horario = new TimeSpan(11, 0, 0), Observacoes = "Reavaliação" },
            new Consulta { Id = 8, PacienteId = 3, MedicoId = 4, Data = new DateTime(2026, 12, 10), Horario = new TimeSpan(15, 0, 0), Observacoes = "Retorno dermatológico" });
    }
}
