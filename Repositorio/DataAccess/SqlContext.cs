using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio.DataAccess;

public class SqlContext: DbContext
{
    public DbSet<Usuario> usuarios { get; set; }
    
    public DbSet<Equipo> equipos { get; set; }
    
    public DbSet<Estadio>  estadios { get; set; }
    
    public DbSet<Partido> partidos { get; set; }
    
    public DbSet<Log> logs { get; set; }

    public DbSet<Grupo> grupos { get; set; }

    public DbSet<ParametrosFixture> parametrosFixture { get; set; }
    
    public DbSet<Notificacion> notificaciones { get; set; }

    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).ValueGeneratedOnAdd();
            entity.Property(u => u.Nombre).HasMaxLength(60);
            entity.Property(u => u.Apellido).HasMaxLength(60);
            entity.Property(u => u.Email).HasMaxLength(120);
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        modelBuilder.Entity<Estadio>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Ciudad).HasMaxLength(60);
            entity.Property(e => e.Descripcion).HasMaxLength(400);
        });
        
        modelBuilder.Entity<Partido>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedOnAdd();

            entity.Property(p => p.Fecha).IsRequired();

            entity.Property(p => p.GolesLocal);
            entity.Property(p => p.GolesVisitante);
            entity.Property(p => p.DefinicionPenales).IsRequired();

            entity.Property(p => p.AmarillasLocal).IsRequired();
            entity.Property(p => p.RojasLocal).IsRequired();
            entity.Property(p => p.AmarillasVisitante).IsRequired();
            entity.Property(p => p.RojasVisitante).IsRequired();

            entity.Property(p => p.Grupo);
            entity.Property(p => p.Fase);
            entity.Property(p => p.Etiqueta).HasMaxLength(80);

            entity.HasOne(p => p.Estadio)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.EquipoLocal)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.EquipoVisitante)
                .WithMany()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Vencedor)
                .WithMany()
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Ignore(p => p.Jugado);
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Id).ValueGeneratedOnAdd();
            entity.Property(l => l.Timestamp).IsRequired();
            entity.Property(l => l.Usuario).HasMaxLength(60);
            entity.Property(l => l.Accion).HasMaxLength(120);
            entity.Property(l => l.Detalles);
        });

        modelBuilder.Entity<Grupo> (entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Id).ValueGeneratedOnAdd();
            entity.Property(g => g.Nombre).IsRequired();
            entity.HasIndex(g => g.Nombre).IsUnique();
            entity.HasData(
                new Grupo(Grupos.A) { Id = 1 },
                new Grupo(Grupos.B) { Id = 2 },
                new Grupo(Grupos.C) { Id = 3 },
                new Grupo(Grupos.D) { Id = 4 },
                new Grupo(Grupos.E) { Id = 5 },
                new Grupo(Grupos.F) { Id = 6 },
                new Grupo(Grupos.G) { Id = 7 },
                new Grupo(Grupos.H) { Id = 8 },
                new Grupo(Grupos.I) { Id = 9 },
                new Grupo(Grupos.J) { Id = 10 },
                new Grupo(Grupos.K) { Id = 11 },
                new Grupo(Grupos.L) { Id = 12 });

            entity.HasMany(g => g.Equipos)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "GrupoEquipo",
                    right => right.HasOne<Equipo>()
                        .WithMany()
                        .HasForeignKey("EquipoId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left.HasOne<Grupo>()
                        .WithMany()
                        .HasForeignKey("GrupoId")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("GrupoEquipo");
                        join.HasKey("GrupoId", "EquipoId");
                    });
        });

        modelBuilder.Entity<ParametrosFixture>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedOnAdd();
            entity.Property(p => p.MotorSimulacion).IsRequired().HasMaxLength(60);
        });

        modelBuilder.Entity<Notificacion>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(l => l.Id).ValueGeneratedOnAdd();
        });
    }
    
}
