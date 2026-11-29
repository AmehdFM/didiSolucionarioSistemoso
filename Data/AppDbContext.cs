using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SolucionarioSistemoso.Models;

namespace SolucionarioSistemoso.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Material> Materiales => Set<Material>();
        public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
        public DbSet<TipoContenido> TiposContenido => Set<TipoContenido>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(u => u.Correo).HasColumnName("correo").HasColumnType("varchar").IsRequired();
                entity.Property(u => u.Contrasena).HasColumnName("contrasena").HasColumnType("varchar").IsRequired();
                entity.HasIndex(u => u.Correo).IsUnique();
            });

            modelBuilder.Entity<TipoContenido>(entity =>
            {
                entity.ToTable("tipo_contenido");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(t => t.Nombre).HasColumnName("nombre").HasColumnType("varchar").IsRequired();
            });

            modelBuilder.Entity<Etiqueta>(entity =>
            {
                entity.ToTable("etiqueta");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar").IsRequired();
            });

            modelBuilder.Entity<Material>(entity =>
            {
                entity.ToTable("material");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(m => m.Titulo).HasColumnName("titulo").HasColumnType("varchar").IsRequired();
                entity.Property(m => m.TipoContenidoId).HasColumnName("tipo_contenido_id");

                // Conserva el diccionario del modelo y lo almacena como JSON en PostgreSQL.
                var contenido = entity.Property(m => m.Contenido)
                    .HasColumnName("contenido")
                    .HasColumnType("jsonb")
                    .IsRequired()
                    .HasConversion(
                        value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                        value => JsonSerializer.Deserialize<Dictionary<string, string>>(value, (JsonSerializerOptions?)null)!);

                // Detecta tambien cambios hechos dentro del diccionario existente.
                contenido.Metadata.SetValueComparer(new ValueComparer<Dictionary<string, string>>(
                    (left, right) => left != null && right != null
                        && left.Count == right.Count
                        && left.All(pair => right.ContainsKey(pair.Key) && right[pair.Key] == pair.Value),
                    value => value.OrderBy(pair => pair.Key).Aggregate(0,
                        (hash, pair) => HashCode.Combine(hash, pair.Key, pair.Value)),
                    value => new Dictionary<string, string>(value)));

                entity.HasOne(m => m.TipoContenido)
                    .WithMany(t => t.Materiales)
                    .HasForeignKey(m => m.TipoContenidoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(m => m.Etiquetas)
                    .WithMany(e => e.Materiales)
                    .UsingEntity<Dictionary<string, object>>(
                        "material_etiqueta",
                        join => join.HasOne<Etiqueta>().WithMany().HasForeignKey("etiqueta_id"),
                        join => join.HasOne<Material>().WithMany().HasForeignKey("material_id"),
                        join =>
                        {
                            join.ToTable("material_etiqueta");
                            join.HasKey("material_id", "etiqueta_id");
                        });

                entity.HasMany(m => m.Usuarios)
                    .WithMany(u => u.Materiales)
                    .UsingEntity<Dictionary<string, object>>(
                        "material_usuario",
                        join => join.HasOne<Usuario>().WithMany().HasForeignKey("usuario_id"),
                        join => join.HasOne<Material>().WithMany().HasForeignKey("material_id"),
                        join =>
                        {
                            join.ToTable("material_usuario");
                            join.HasKey("material_id", "usuario_id");
                        });
            });
        }
    }
}
