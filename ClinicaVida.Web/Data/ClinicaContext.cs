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
    }
}
