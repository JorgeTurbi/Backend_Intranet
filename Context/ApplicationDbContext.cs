using BackendIntranet.Entitties;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Context;

public class ApplicationDbContext : DbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    //Dbsets
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Session> Sessions { get; set; } = null!;
    public DbSet<Departamento> Departamentos { get; set; } = null!;
    public DbSet<Categoria> Categorias { get; set; } = null!;
    public DbSet<Documento> Documentos { get; set; } = null!;

    public DbSet<Comunicacion> Comunicaciones { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Documento>()
            .HasOne(d => d.User)
            .WithMany(u => u.Documentos) // o .WithMany(u => u.Documentos) si lo tienes
            .HasForeignKey(d => d.UserId)
            .HasPrincipalKey(u => u.Id);



        // 🔹 Relación 1:N
        modelBuilder.Entity<User>()
            .HasOne(u => u.Departamento)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DepartamentoId)
            .OnDelete(DeleteBehavior.NoAction); // Evita borrado en cascada

        // 🔹 Datos por defecto para Departamentos
        modelBuilder.Entity<Departamento>().HasData(
            new Departamento { Id = 1, Nombre = "Tecnología" },
            new Departamento { Id = 2, Nombre = "Recursos Humanos" },
            new Departamento { Id = 3, Nombre = "Operaciones" },
            new Departamento { Id = 4, Nombre = "Dirección General" },
            new Departamento { Id = 5, Nombre = "Dirección Ejecutiva" },
            new Departamento { Id = 6, Nombre = "Relaciones Públicas" },
            new Departamento { Id = 7, Nombre = "Mantenimiento" },
            new Departamento { Id = 8, Nombre = "Asuntos Civiles" }
        );

        base.OnModelCreating(modelBuilder);

        // Relación Aplicante 1:N AplicacionVacante

    }
}
