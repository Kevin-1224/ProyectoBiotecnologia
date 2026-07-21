using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Zoologico.Modelos;

namespace Zoologico.Api.Data
{
    public class ZoologicoApiContext : DbContext
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public ZoologicoApiContext(DbContextOptions<ZoologicoApiContext> options, IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Usuarios y autenticación
        public DbSet<Usuario> Usuarios { get; set; } = default!;
        public DbSet<Rol> Roles { get; set; } = default!;
        public DbSet<TipoIdentificacion> TiposIdentificacion { get; set; } = default!;
        public DbSet<GeneroUsuario> GenerosUsuarios { get; set; } = default!;

        // Taxonomía de 8 niveles
        public DbSet<Dominio> Dominios { get; set; } = default!;
        public DbSet<Reino> Reinos { get; set; } = default!;
        public DbSet<Filo> Filos { get; set; } = default!;
        public DbSet<Clase> Clases { get; set; } = default!;
        public DbSet<Orden> Ordenes { get; set; } = default!;
        public DbSet<Familia> Familias { get; set; } = default!;
        public DbSet<Genero> Generos { get; set; } = default!;
        public DbSet<Especie> Especies { get; set; } = default!;
        public DbSet<TipoPlanta> TiposPlanta { get; set; } = default!; // Si se quiere mantener el tipo de planta

        // Plantas madre y permisos
        public DbSet<PlantaMadre> PlantasMadre { get; set; } = default!;
        public DbSet<PermisoAmbiental> PermisosAmbientales { get; set; } = default!;

        // Proyectos
        public DbSet<Proyecto> Proyectos { get; set; } = default!;
        public DbSet<ProyectoUsuario> ProyectosUsuarios { get; set; } = default!;

        // Lotes de cultivo y catálogos
        public DbSet<LoteCultivo> LotesCultivo { get; set; } = default!;
        public DbSet<Muestra> Muestras { get; set; } = default!;
        public DbSet<MedioCultivo> MediosCultivo { get; set; } = default!;
        public DbSet<FaseCultivo> FasesCultivo { get; set; } = default!;
        public DbSet<TipoCultivo> TiposCultivo { get; set; } = default!;
        public DbSet<UbicacionFisica> UbicacionesFisicas { get; set; } = default!;

        // Monitoreos y documentos
        public DbSet<MonitoreoFitosanitario> MonitoreosFitosanitarios { get; set; } = default!;
        public DbSet<Documento> Documentos { get; set; } = default!;

        // Equipos y reservas
        public DbSet<Equipo> Equipos { get; set; } = default!;
        public DbSet<ReservaEquipo> ReservasEquipo { get; set; } = default!;

        // Reactivos y tareas
        public DbSet<Reactivo> Reactivos { get; set; } = default!;
        public DbSet<TareaOperativa> TareasOperativas { get; set; } = default!;

        // Auditoría
        public DbSet<Bitacora> Bitacora { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar todas las llaves (Primarias y Foráneas) de tipo string como character varying(50)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var primaryKey = entityType.FindPrimaryKey();
                if (primaryKey != null)
                {
                    foreach (var prop in primaryKey.Properties)
                    {
                        if (prop.ClrType == typeof(string))
                        {
                            prop.SetMaxLength(50);
                            prop.SetColumnType("character varying(50)");
                        }
                    }
                }

                foreach (var foreignKey in entityType.GetForeignKeys())
                {
                    foreach (var prop in foreignKey.Properties)
                    {
                        if (prop.ClrType == typeof(string))
                        {
                            prop.SetMaxLength(50);
                            prop.SetColumnType("character varying(50)");
                        }
                    }
                }
            }

            // =====================================================
            // Nombres de tabla (coinciden con el esquema de la BD)
            // =====================================================
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Rol>().ToTable("Roles");
            modelBuilder.Entity<TipoIdentificacion>().ToTable("TiposIdentificacion");
            modelBuilder.Entity<GeneroUsuario>().ToTable("GenerosUsuarios");
            
            modelBuilder.Entity<Dominio>().ToTable("Dominios");
            modelBuilder.Entity<Reino>().ToTable("Reinos");
            modelBuilder.Entity<Filo>().ToTable("Filos");
            modelBuilder.Entity<Clase>().ToTable("Clases");
            modelBuilder.Entity<Orden>().ToTable("Ordenes");
            modelBuilder.Entity<Familia>().ToTable("Familias");
            modelBuilder.Entity<Genero>().ToTable("Generos");
            modelBuilder.Entity<TipoPlanta>().ToTable("TiposPlanta");
            modelBuilder.Entity<Especie>().ToTable("Especies");
            modelBuilder.Entity<PlantaMadre>().ToTable("PlantasMadre");
            modelBuilder.Entity<PermisoAmbiental>().ToTable("PermisosAmbientales");
            modelBuilder.Entity<Proyecto>().ToTable("Proyectos");
            modelBuilder.Entity<ProyectoUsuario>().ToTable("ProyectosUsuarios");
            modelBuilder.Entity<LoteCultivo>().ToTable("LotesCultivo");
            modelBuilder.Entity<MedioCultivo>().ToTable("MediosCultivo");
            modelBuilder.Entity<FaseCultivo>().ToTable("FasesCultivo");
            modelBuilder.Entity<TipoCultivo>().ToTable("TiposCultivo");
            modelBuilder.Entity<UbicacionFisica>().ToTable("UbicacionesFisicas");
            modelBuilder.Entity<MonitoreoFitosanitario>().ToTable("MonitoreosFitosanitarios");
            modelBuilder.Entity<Documento>().ToTable("Documentos");
            modelBuilder.Entity<Equipo>().ToTable("Equipos");
            modelBuilder.Entity<ReservaEquipo>().ToTable("ReservasEquipo");
            modelBuilder.Entity<Reactivo>().ToTable("Reactivos");
            modelBuilder.Entity<TareaOperativa>().ToTable("TareasOperativas");

            // =====================================================
            // Global Query Filters (Soft Delete)
            // =====================================================
            modelBuilder.Entity<Usuario>().HasQueryFilter(u => !u.BorradoLogico);
            modelBuilder.Entity<Dominio>().HasQueryFilter(d => !d.BorradoLogico);
            modelBuilder.Entity<Reino>().HasQueryFilter(r => !r.BorradoLogico);
            modelBuilder.Entity<Filo>().HasQueryFilter(f => !f.BorradoLogico);
            modelBuilder.Entity<Clase>().HasQueryFilter(c => !c.BorradoLogico);
            modelBuilder.Entity<Orden>().HasQueryFilter(o => !o.BorradoLogico);
            modelBuilder.Entity<Familia>().HasQueryFilter(f => !f.BorradoLogico);
            modelBuilder.Entity<Genero>().HasQueryFilter(g => !g.BorradoLogico);
            modelBuilder.Entity<Especie>().HasQueryFilter(e => !e.BorradoLogico);
            modelBuilder.Entity<GeneroUsuario>().HasQueryFilter(g => !g.BorradoLogico);
            modelBuilder.Entity<PlantaMadre>().HasQueryFilter(pm => !pm.BorradoLogico);

            // =====================================================
            // USUARIO → Rol, TipoIdentificacion, Genero
            // =====================================================
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.TipoIdentificacion)
                .WithMany(ti => ti.Usuarios)
                .HasForeignKey(u => u.IdTipoIdentificacion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Genero)
                .WithMany(g => g.Usuarios)
                .HasForeignKey(u => u.IdGenero)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // JERARQUÍA TAXONÓMICA (8 NIVELES)
            // =====================================================
            modelBuilder.Entity<Reino>()
                .HasOne(r => r.Dominio)
                .WithMany(d => d.Reinos)
                .HasForeignKey(r => r.DominioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Filo>()
                .HasOne(f => f.Reino)
                .WithMany(r => r.Filos)
                .HasForeignKey(f => f.ReinoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Clase>()
                .HasOne(c => c.Filo)
                .WithMany(f => f.Clases)
                .HasForeignKey(c => c.FiloId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Orden>()
                .HasOne(o => o.Clase)
                .WithMany(c => c.Ordenes)
                .HasForeignKey(o => o.ClaseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Familia>()
                .HasOne(f => f.Orden)
                .WithMany(o => o.Familias)
                .HasForeignKey(f => f.OrdenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Genero>()
                .HasOne(g => g.Familia)
                .WithMany(f => f.Generos)
                .HasForeignKey(g => g.FamiliaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Especie>()
                .HasOne(e => e.Genero)
                .WithMany(g => g.Especies)
                .HasForeignKey(e => e.GeneroId)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // PLANTA MADRE → Especie, Proyecto, Usuario
            // =====================================================
            modelBuilder.Entity<PlantaMadre>()
                .HasOne(pm => pm.Especie)
                .WithMany(e => e.PlantasMadres)
                .HasForeignKey(pm => pm.IdEspecie)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Proyecto>()
                .HasOne(p => p.PlantaMadre)
                .WithMany()
                .HasForeignKey(p => p.IdPlantaMadre)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlantaMadre>()
                .HasOne(pm => pm.Usuario)
                .WithMany()
                .HasForeignKey(pm => pm.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================================================
            // PERMISO AMBIENTAL → PlantaMadre
            // =====================================================
            modelBuilder.Entity<PermisoAmbiental>()
                .HasOne(pa => pa.PlantaMadre)
                .WithMany(pm => pm.PermisosAmbientales)
                .HasForeignKey(pa => pa.IdPlantaMadre)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // PROYECTO USUARIO → Proyecto, Usuario
            // =====================================================
            modelBuilder.Entity<ProyectoUsuario>()
                .HasOne(pu => pu.Proyecto)
                .WithMany(p => p.ProyectosUsuarios)
                .HasForeignKey(pu => pu.IdProyecto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProyectoUsuario>()
                .HasOne(pu => pu.Usuario)
                .WithMany(u => u.ProyectosUsuarios)
                .HasForeignKey(pu => pu.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // LOTE CULTIVO → PlantaMadre, LotePadre, MedioCultivo,
            //                 Proyecto, UbicacionFisica, FaseCultivo,
            //                 TipoCultivo, Usuario
            // =====================================================
            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.PlantaMadre)
                .WithMany(pm => pm.LotesCultivo)
                .HasForeignKey(lc => lc.IdPlantaMadre)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.LotePadre)
                .WithMany(lc => lc.SubLotes)
                .HasForeignKey(lc => lc.IdLotePadre)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.MedioCultivo)
                .WithMany(mc => mc.LotesCultivo)
                .HasForeignKey(lc => lc.IdMedioCultivo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.Proyecto)
                .WithMany(p => p.LotesCultivo)
                .HasForeignKey(lc => lc.IdProyecto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.UbicacionFisica)
                .WithMany(uf => uf.LotesCultivo)
                .HasForeignKey(lc => lc.IdUbicacionFisica)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.FaseCultivo)
                .WithMany(fc => fc.LotesCultivo)
                .HasForeignKey(lc => lc.IdFaseCultivo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.TipoCultivo)
                .WithMany(tc => tc.LotesCultivo)
                .HasForeignKey(lc => lc.IdTipoCultivo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoteCultivo>()
                .HasOne(lc => lc.Usuario)
                .WithMany()
                .HasForeignKey(lc => lc.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================================================
            // MONITOREO FITOSANITARIO → LoteCultivo, Usuario
            // =====================================================
            modelBuilder.Entity<MonitoreoFitosanitario>()
                .HasOne(mf => mf.LoteCultivo)
                .WithMany(lc => lc.Monitoreos)
                .HasForeignKey(mf => mf.IdLoteCultivo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonitoreoFitosanitario>()
                .HasOne(mf => mf.Usuario)
                .WithMany(u => u.Monitoreos)
                .HasForeignKey(mf => mf.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // DOCUMENTO → Usuario, LoteCultivo (opcional), Proyecto (opcional)
            // =====================================================
            modelBuilder.Entity<Documento>()
                .HasOne(d => d.Usuario)
                .WithMany(u => u.Documentos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Documento>()
                .HasOne(d => d.LoteCultivo)
                .WithMany(lc => lc.Documentos)
                .HasForeignKey(d => d.IdLoteCultivo)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Documento>()
                .HasOne(d => d.Proyecto)
                .WithMany(p => p.Documentos)
                .HasForeignKey(d => d.IdProyecto)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================================================
            // RESERVA EQUIPO → Equipo, Usuario
            // =====================================================
            modelBuilder.Entity<ReservaEquipo>()
                .HasOne(re => re.Equipo)
                .WithMany(e => e.Reservas)
                .HasForeignKey(re => re.IdEquipo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReservaEquipo>()
                .HasOne(re => re.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(re => re.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // TAREA OPERATIVA → Usuario
            // =====================================================
            modelBuilder.Entity<TareaOperativa>()
                .HasOne(to => to.Usuario)
                .WithMany(u => u.TareasOperativas)
                .HasForeignKey(to => to.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public override async Task<int> SaveChangesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            var user = _httpContextAccessor?.HttpContext?.Request?.Headers["X-User-Email"].ToString();
            if (string.IsNullOrEmpty(user))
            {
                user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name ?? "Sistema";
                if (string.IsNullOrEmpty(user)) user = "Sistema";
            }

            var auditEntries = new List<(Bitacora Log, Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry Entry)>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is Bitacora) continue;
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    var action = entry.State.ToString();
                    var tableName = entry.Entity.GetType().Name;
                    string? estadoAnterior = null;
                    string? estadoNuevo = null;

                    if (entry.Entity is ISoftDelete && entry.State == EntityState.Modified)
                    {
                        var prop = entry.Property("BorradoLogico");
                        if (prop != null && prop.IsModified && (bool)prop.CurrentValue == true)
                        {
                            action = "Borrado Lógico";
                        }
                    }

                    var details = "";
                    if (entry.State == EntityState.Modified)
                    {
                        var changes = new List<string>();
                        foreach (var prop in entry.OriginalValues.Properties)
                        {
                            var original = entry.OriginalValues[prop];
                            var current = entry.CurrentValues[prop];
                            if (!Equals(original, current))
                            {
                                changes.Add($"{prop.Name}: {original} -> {current}");

                                // Track state transitions
                                if (prop.Name == "Estado" || prop.Name == "EstadoFitosanitario")
                                {
                                    estadoAnterior = original?.ToString();
                                    estadoNuevo = current?.ToString();
                                    action = "Cambio de Estado";
                                }
                            }
                        }
                        details = string.Join(", ", changes);
                    }
                    else if (entry.State == EntityState.Added)
                    {
                        details = "Registro creado.";
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        details = "Registro eliminado físicamente.";
                    }

                    var auditLog = new Bitacora
                    {
                        Id = "BIT-" + Guid.NewGuid().ToString("N").Substring(0, 6),
                        Usuario = user,
                        FechaHora = DateTime.UtcNow,
                        Accion = action,
                        TablaAfectada = tableName,
                        Detalles = details,
                        EstadoAnterior = estadoAnterior,
                        EstadoNuevo = estadoNuevo
                    };

                    auditEntries.Add((auditLog, entry));
                }
            }

            // Save the original entities first
            var result = await base.SaveChangesAsync(cancellationToken);

            if (auditEntries.Any())
            {
                foreach (var audit in auditEntries)
                {
                    var keyName = audit.Entry.Metadata.FindPrimaryKey()?.Properties.FirstOrDefault()?.Name;
                    if (keyName != null)
                    {
                        var idVal = audit.Entry.Property(keyName).CurrentValue;
                        audit.Log.RegistroId = idVal?.ToString() ?? string.Empty;
                    }
                    Bitacora.Add(audit.Log);
                }
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }

    public class ZoologicoApiContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<ZoologicoApiContext>
    {
        public ZoologicoApiContext CreateDbContext(string[] args)
        {
            // Using the exact connection string from appsettings.json to avoid path resolution issues in Visual Studio PM Console
            var connectionString = "Server=localhost;Port=5433;User id=postgres;database=biotecnologiaP;Password=1224";

            var optionsBuilder = new DbContextOptionsBuilder<ZoologicoApiContext>();
            optionsBuilder.UseNpgsql(connectionString);

            // We pass null for IHttpContextAccessor at design time since auditing doesn't happen during migrations
            return new ZoologicoApiContext(optionsBuilder.Options, null);
        }
    }
}
