using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Text.Json;
using Zoologico.Api.Data;
using Zoologico.Modelos;

namespace Zoologico.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .CreateLogger();

            Log.Information("Iniciado el proceso de LOGGER.");

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddDbContext<ZoologicoApiContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("ZoologicoApiContext") ?? throw new InvalidOperationException("Connection string 'ZoologicoApiContext' not found.")));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddControllers()
                .AddNewtonsoftJson(options =>
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                );

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<ZoologicoApiContext>();
                    context.Database.Migrate();
                    SeedData(context);
                    Log.Information("Migraciones y seeding completados correctamente.");
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex, "Ocurrio un error al aplicar las migraciones o seeding de la base de datos.");
                }
                // END OF SEEDING

                // Quick sanitization of corrupted data in DB
                var contextSanitize = services.GetRequiredService<ZoologicoApiContext>();
                var corruptedProyectos = contextSanitize.Proyectos.Where(p => p.NombreProyecto.Contains("Ã") || p.TipoProyecto.Contains("Ã")).ToList();
                foreach (var cp in corruptedProyectos)
                {
                    cp.NombreProyecto = "Propagacion de Orquideas Nativas";
                    cp.TipoProyecto = "Investigacion";
                }

                if (corruptedProyectos.Any())
                {
                    contextSanitize.SaveChanges();
                }

                var corruptedFases = contextSanitize.FasesCultivo.Where(f => f.NombreFase.Contains("Ã")).ToList();
                foreach(var cf in corruptedFases) {
                    cf.NombreFase = cf.NombreFase.Replace("ÃƒÂ³", "o").Replace("Ã", "i");
                }

                var corruptedMuestras = contextSanitize.Muestras.Where(m => m.EstadoBiologico.Contains("Ã")).ToList();
                foreach(var cm in corruptedMuestras) {
                    cm.EstadoBiologico = cm.EstadoBiologico.Replace("ÃƒÂ³", "o").Replace("Ã", "i");
                }

                var corruptedTipos = contextSanitize.TiposIdentificacion.Where(t => t.NombreTipo.Contains("Ã")).ToList();
                foreach(var ct in corruptedTipos) {
                    ct.NombreTipo = ct.NombreTipo.Replace("ÃƒÂ©", "e").Replace("Ã", "e");
                }

                var corruptedEspecies = contextSanitize.Especies.Where(e => e.NombreComun.Contains("Ã")).ToList();
                foreach(var ce in corruptedEspecies) {
                    ce.NombreComun = ce.NombreComun.Replace("ÃƒÂ­", "i").Replace("Ã", "i");
                }
                
                var corruptedPlantas = contextSanitize.PlantasMadre.Where(p => p.EstadoFitosanitario.Contains("Ã")).ToList();
                foreach(var cp in corruptedPlantas) {
                    cp.EstadoFitosanitario = cp.EstadoFitosanitario.Replace("ÃƒÂ³", "o").Replace("Ã", "o");
                }

                if (corruptedFases.Any() || corruptedMuestras.Any() || corruptedTipos.Any() || corruptedEspecies.Any() || corruptedPlantas.Any()) {
                    contextSanitize.SaveChanges();
                }
            }

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }

        private static void SeedData(ZoologicoApiContext context)
        {
            // Roles
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Rol {

                        Id = "ROL-0dcca0",
NombreRol = "Administrador" },
                    new Rol {

                        Id = "ROL-604b18",
NombreRol = "TÃƒÂ©cnico" },
                    new Rol {

                        Id = "ROL-bad3cb",
NombreRol = "Tesista" },
                    new Rol {

                        Id = "ROL-b66538",
NombreRol = "Invitado" }
                );
                context.SaveChanges();
            }

            // Tipos de IdentificaciÃƒÂ³n
            if (!context.TiposIdentificacion.Any())
            {
                context.TiposIdentificacion.AddRange(
                    new TipoIdentificacion {

                        Id = "TIP-2ce6d6",
NombreTipo = "CÃƒÂ©dula" },
                    new TipoIdentificacion {

                        Id = "TIP-f73f48",
NombreTipo = "Pasaporte" },
                    new TipoIdentificacion {

                        Id = "TIP-bfaa83",
NombreTipo = "RUC" }
                );
                context.SaveChanges();
            }

            // Géneros de Usuario
            if (!context.GenerosUsuarios.Any())
            {
                context.GenerosUsuarios.AddRange(
                    new GeneroUsuario {

                        Id = "GEN-59f483",
NombreGenero = "Masculino" },
                    new GeneroUsuario {

                        Id = "GEN-ffed62",
NombreGenero = "Femenino" },
                    new GeneroUsuario {

                        Id = "GEN-027e23",
NombreGenero = "Otro" }
                );
                context.SaveChanges();
            }

            // TaxonomÃƒÂ­a (8 niveles)
            if (!context.Dominios.Any())
            {
                var dom = new Dominio {

                        Id = "DOM-bac4d6",
NombreDominio = "Eukaryota" };
                context.Dominios.Add(dom);
                context.SaveChanges();

                var reino = new Reino {

                        Id = "REI-1c5ac1",
NombreReino = "Plantae", DominioId = dom.Id };
                context.Reinos.Add(reino);
                context.SaveChanges();

                var filo = new Filo {

                        Id = "FIL-9a37d4",
NombreFilo = "Tracheophyta", ReinoId = reino.Id };
                context.Filos.Add(filo);
                context.SaveChanges();

                // === CLASE 1: Liliopsida (Orquídeas + Maíz son MonocotiledÃƒÂ³neas) ===
                var claseLiliopsida = new Clase {

                        Id = "CLA-de894f",
NombreClase = "Liliopsida", FiloId = filo.Id };
                context.Clases.Add(claseLiliopsida);

                // === CLASE 2: Magnoliopsida (Dicotiledóneas - Diente de León) ===
                var claseMagnoliopsida = new Clase {

                        Id = "CLA-027a9b",
NombreClase = "Magnoliopsida", FiloId = filo.Id };
                context.Clases.Add(claseMagnoliopsida);
                context.SaveChanges();

                // --- ORQUÃƒÂDEAS (Liliopsida -> Asparagales) ---
                var ordenAsparagales = new Orden {

                        Id = "ORD-fe695f",
NombreOrden = "Asparagales", ClaseId = claseLiliopsida.Id };
                context.Ordenes.Add(ordenAsparagales);

                // --- MAÃƒÂZ (Liliopsida -> Poales) ---
                var ordenPoales = new Orden {

                        Id = "ORD-dec317",
NombreOrden = "Poales", ClaseId = claseLiliopsida.Id };
                context.Ordenes.Add(ordenPoales);

                // --- DIENTE DE LEÃƒâ€œN (Magnoliopsida -> Asterales) ---
                var ordenAsterales = new Orden {

                        Id = "ORD-4301d4",
NombreOrden = "Asterales", ClaseId = claseMagnoliopsida.Id };
                context.Ordenes.Add(ordenAsterales);
                context.SaveChanges();

                // --- Familias ---
                var famOrch = new Familia {

                        Id = "FAM-306934",
NombreFamilia = "Orchidaceae", OrdenId = ordenAsparagales.Id };
                var famPoaceae = new Familia {

                        Id = "FAM-6ea104",
NombreFamilia = "Poaceae", OrdenId = ordenPoales.Id };
                var famAsteraceae = new Familia {

                        Id = "FAM-6197ed",
NombreFamilia = "Asteraceae", OrdenId = ordenAsterales.Id };
                context.Familias.AddRange(famOrch, famPoaceae, famAsteraceae);
                context.SaveChanges();

                // --- Géneros ---
                var genCat = new Genero {

                        Id = "GEN-f1af5a",
NombreGenero = "Cattleya", FamiliaId = famOrch.Id };
                var genVan = new Genero {

                        Id = "GEN-404c06",
NombreGenero = "Vanilla", FamiliaId = famOrch.Id };
                var genZea = new Genero {

                        Id = "GEN-9e2c8a",
NombreGenero = "Zea", FamiliaId = famPoaceae.Id };
                var genTar = new Genero {

                        Id = "GEN-179f2f",
NombreGenero = "Taraxacum", FamiliaId = famAsteraceae.Id };
                context.Generos.AddRange(genCat, genVan, genZea, genTar);
                context.SaveChanges();

                // --- Especies ---
                context.Especies.AddRange(
                    new Especie
                    {

                        Id = "ESP-63c1a3",
NombreCientifico = "Cattleya spp.",
                        NombreComun = "Orquídea Cattleya",
                        Descripcion = "Género de Orquídeas epifitas nativas de América tropical.",
                        GeneroId = genCat.Id
                    },
                    new Especie
                    {

                        Id = "ESP-732695",
NombreCientifico = "Vanilla planifolia",
                        NombreComun = "Vainilla",
                        Descripcion = "Orquídea trepadora productora de vainilla.",
                        GeneroId = genVan.Id
                    },
                    new Especie
                    {

                        Id = "ESP-59f692",
NombreCientifico = "Zea mays",
                        NombreComun = "Maíz (Imbabura)",
                        Descripcion = "GramÃƒÂ­nea cultivada ampliamente en la provincia de Imbabura, Ecuador. Variedad andina de gran importancia cultural y alimentaria.",
                        GeneroId = genZea.Id
                    },
                    new Especie
                    {

                        Id = "ESP-ab5653",
NombreCientifico = "Taraxacum officinale",
                        NombreComun = "Diente de León",
                        Descripcion = "Planta herbÃƒÂ¡cea de la familia Asteraceae, conocida por sus propiedades medicinales y su amplia distribuciÃƒÂ³n.",
                        GeneroId = genTar.Id
                    }
                );
                context.SaveChanges();
            }

            // Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬ Seed incremental: Maíz (Imbabura) Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬
            if (!context.Especies.Any(e => e.NombreCientifico == "Zea mays"))
            {
                // Reutilizar la jerarquÃƒÂ­a existente de Tracheophyta -> Liliopsida
                var filo = context.Filos.FirstOrDefault(f => f.NombreFilo == "Tracheophyta");
                var claseLiliopsida = filo != null
                    ? context.Clases.FirstOrDefault(c => c.NombreClase == "Liliopsida" && c.FiloId == filo.Id)
                    : null;

                if (claseLiliopsida != null)
                {
                    var ordenPoales = context.Ordenes.FirstOrDefault(o => o.NombreOrden == "Poales")
                                      ?? new Orden {

                        Id = "ORD-085270",
NombreOrden = "Poales", ClaseId = claseLiliopsida.Id };
                    if (string.IsNullOrEmpty(ordenPoales.Id)) context.Ordenes.Add(ordenPoales);
                    context.SaveChanges();

                    var famPoaceae = context.Familias.FirstOrDefault(f => f.NombreFamilia == "Poaceae")
                                    ?? new Familia {

                        Id = "FAM-371208",
NombreFamilia = "Poaceae", OrdenId = ordenPoales.Id };
                    if (string.IsNullOrEmpty(famPoaceae.Id)) context.Familias.Add(famPoaceae);
                    context.SaveChanges();

                    var genZea = context.Generos.FirstOrDefault(g => g.NombreGenero == "Zea")
                                 ?? new Genero {

                        Id = "GEN-f532d0",
NombreGenero = "Zea", FamiliaId = famPoaceae.Id };
                    if (string.IsNullOrEmpty(genZea.Id)) context.Generos.Add(genZea);
                    context.SaveChanges();

                    context.Especies.Add(new Especie
                    {

                        Id = "ESP-d016f2",
NombreCientifico = "Zea mays",
                        NombreComun = "Maíz (Imbabura)",
                        Descripcion = "GramÃƒÂ­nea cultivada ampliamente en la provincia de Imbabura, Ecuador. Variedad andina de gran importancia cultural y alimentaria.",
                        GeneroId = genZea.Id
                    });
                    context.SaveChanges();
                }
            }

            // Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬ Seed incremental: Diente de León Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬Ã¢â€â‚¬
            if (!context.Especies.Any(e => e.NombreCientifico == "Taraxacum officinale"))
            {
                var filo = context.Filos.FirstOrDefault(f => f.NombreFilo == "Tracheophyta");

                // Clase Magnoliopsida (Dicotiledóneas)
                var claseMagnoliopsida = filo != null
                    ? (context.Clases.FirstOrDefault(c => c.NombreClase == "Magnoliopsida")
                       ?? new Clase {

                        Id = "CLA-20daae",
NombreClase = "Magnoliopsida", FiloId = filo.Id })
                    : null;

                if (claseMagnoliopsida != null)
                {
                    if (string.IsNullOrEmpty(claseMagnoliopsida.Id)) context.Clases.Add(claseMagnoliopsida);
                    context.SaveChanges();

                    var ordenAsterales = context.Ordenes.FirstOrDefault(o => o.NombreOrden == "Asterales")
                                         ?? new Orden {

                        Id = "ORD-886431",
NombreOrden = "Asterales", ClaseId = claseMagnoliopsida.Id };
                    if (string.IsNullOrEmpty(ordenAsterales.Id)) context.Ordenes.Add(ordenAsterales);
                    context.SaveChanges();

                    var famAsteraceae = context.Familias.FirstOrDefault(f => f.NombreFamilia == "Asteraceae")
                                        ?? new Familia {

                        Id = "FAM-fb1ddd",
NombreFamilia = "Asteraceae", OrdenId = ordenAsterales.Id };
                    if (string.IsNullOrEmpty(famAsteraceae.Id)) context.Familias.Add(famAsteraceae);
                    context.SaveChanges();

                    var genTar = context.Generos.FirstOrDefault(g => g.NombreGenero == "Taraxacum")
                                 ?? new Genero {

                        Id = "GEN-3b7efb",
NombreGenero = "Taraxacum", FamiliaId = famAsteraceae.Id };
                    if (string.IsNullOrEmpty(genTar.Id)) context.Generos.Add(genTar);
                    context.SaveChanges();
                    context.Especies.Add(new Especie
                    {
                        Id = "ESP-cf5463",
                        NombreCientifico = "Taraxacum officinale",
                        NombreComun = "Diente de León",
                        Descripcion = "Planta herbÃƒÂ¡cea de la familia Asteraceae, conocida por sus propiedades medicinales y su amplia distribuciÃƒÂ³n.",
                        GeneroId = genTar.Id
                    });
                    context.SaveChanges();
                }
            }

            // ─── Seed incremental: Nuevas Especies (Dionaea, Anthurium, Chrysanthemum) ───
            if (!context.Especies.Any(e => e.NombreCientifico.Contains("Dionaea")))
            {
                var claseMagnoliopsida = context.Clases.FirstOrDefault(c => c.NombreClase == "Magnoliopsida");
                if (claseMagnoliopsida != null)
                {
                    var ordenCaryo = context.Ordenes.FirstOrDefault(o => o.NombreOrden == "Caryophyllales")
                                     ?? new Orden { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreOrden = "Caryophyllales", ClaseId = claseMagnoliopsida.Id };
                    if (context.Entry(ordenCaryo).State == EntityState.Detached) context.Ordenes.Add(ordenCaryo);
                    context.SaveChanges();

                    var famDroser = context.Familias.FirstOrDefault(f => f.NombreFamilia == "Droseraceae")
                                    ?? new Familia { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreFamilia = "Droseraceae", OrdenId = ordenCaryo.Id };
                    if (context.Entry(famDroser).State == EntityState.Detached) context.Familias.Add(famDroser);
                    context.SaveChanges();

                    var genDion = context.Generos.FirstOrDefault(g => g.NombreGenero == "Dionaea")
                                  ?? new Genero { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreGenero = "Dionaea", FamiliaId = famDroser.Id };
                    if (context.Entry(genDion).State == EntityState.Detached) context.Generos.Add(genDion);
                    context.SaveChanges();

                    var espDion = new Especie
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        NombreCientifico = "Dionaea muscipula",
                        NombreComun = "Planta carnívora, Venus atrapamoscas",
                        Descripcion = "Herbácea, Perenne. Modelo biológico para investigación científica. Estado: Vulnerable.",
                        GeneroId = genDion.Id
                    };
                    context.Especies.Add(espDion);
                    context.SaveChanges();

                    context.PlantasMadre.Add(new PlantaMadre
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        IdEspecie = espDion.Id,
                        CodigoAsignado = "Dmus-Mad1",
                        FechaIntroduccion = new DateTime(2026, 4, 27, 0, 0, 0, DateTimeKind.Utc),
                        UrlFotografia = "",
                        EstadoFitosanitario = "Sano",
                        TipoExplante = "Semilla",
                        Origen = "Desconocido",
                        UsuarioId = context.Usuarios.FirstOrDefault(u => u.Email == "kevin@ejemplo.com")?.Id
                    });
                    context.SaveChanges();
                }
            }

            if (!context.Especies.Any(e => e.NombreCientifico.Contains("Anthurium")))
            {
                var claseLiliopsida = context.Clases.FirstOrDefault(c => c.NombreClase == "Liliopsida");
                if (claseLiliopsida != null)
                {
                    var ordenAlis = context.Ordenes.FirstOrDefault(o => o.NombreOrden == "Alismatales")
                                     ?? new Orden { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreOrden = "Alismatales", ClaseId = claseLiliopsida.Id };
                    if (context.Entry(ordenAlis).State == EntityState.Detached) context.Ordenes.Add(ordenAlis);
                    context.SaveChanges();

                    var famAraceae = context.Familias.FirstOrDefault(f => f.NombreFamilia == "Araceae")
                                    ?? new Familia { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreFamilia = "Araceae", OrdenId = ordenAlis.Id };
                    if (context.Entry(famAraceae).State == EntityState.Detached) context.Familias.Add(famAraceae);
                    context.SaveChanges();

                    var genAnth = context.Generos.FirstOrDefault(g => g.NombreGenero == "Anthurium")
                                  ?? new Genero { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreGenero = "Anthurium", FamiliaId = famAraceae.Id };
                    if (context.Entry(genAnth).State == EntityState.Detached) context.Generos.Add(genAnth);
                    context.SaveChanges();

                    var espAnth = new Especie
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        NombreCientifico = "Anthurium sp.",
                        NombreComun = "Anturio, flor de flamenco",
                        Descripcion = "Herbácea, Perenne. Planta ornamental, modelo biológico para investigación científica. Nativa.",
                        GeneroId = genAnth.Id
                    };
                    context.Especies.Add(espAnth);
                    context.SaveChanges();

                    context.PlantasMadre.Add(new PlantaMadre
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        IdEspecie = espAnth.Id,
                        CodigoAsignado = "Anth-PlM",
                        FechaIntroduccion = DateTime.UtcNow,
                        UrlFotografia = "",
                        EstadoFitosanitario = "Sano",
                        TipoExplante = "Desconocido",
                        Origen = "Desconocido",
                        UsuarioId = context.Usuarios.FirstOrDefault(u => u.Email == "kevin@ejemplo.com")?.Id
                    });
                    context.SaveChanges();
                }
            }

            if (!context.Especies.Any(e => e.NombreCientifico.Contains("Chrysanthemum")))
            {
                var famAster = context.Familias.FirstOrDefault(f => f.NombreFamilia == "Asteraceae");
                if (famAster != null)
                {
                    var genChry = context.Generos.FirstOrDefault(g => g.NombreGenero == "Chrysanthemum")
                                  ?? new Genero { Id = Guid.NewGuid().ToString("N").Substring(0, 10), NombreGenero = "Chrysanthemum", FamiliaId = famAster.Id };
                    if (context.Entry(genChry).State == EntityState.Detached) context.Generos.Add(genChry);
                    context.SaveChanges();

                    var espChry = new Especie
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        NombreCientifico = "Chrysanthemum morifolium",
                        NombreComun = "Crisantemo",
                        Descripcion = "Herbácea, Perenne. Planta ornamental de importancia hortícola.",
                        GeneroId = genChry.Id
                    };
                    context.Especies.Add(espChry);
                    context.SaveChanges();

                    context.PlantasMadre.Add(new PlantaMadre
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        IdEspecie = espChry.Id,
                        CodigoAsignado = "Chry-xx",
                        FechaIntroduccion = new DateTime(2026, 4, 28, 0, 0, 0, DateTimeKind.Utc),
                        UrlFotografia = "",
                        EstadoFitosanitario = "Sano",
                        TipoExplante = "Meristemo",
                        Origen = "Laboratorio de Biotecnología Vegetal – UTN",
                        UsuarioId = context.Usuarios.FirstOrDefault(u => u.Email == "kevin@ejemplo.com")?.Id
                    });
                    context.SaveChanges();
                }
            }

            // ─── Seed Documentos (Protocolos) ───
            if (!context.Documentos.Any(d => d.Titulo.Contains("Protocolo Dionaea")))
            {
                var admin = context.Usuarios.FirstOrDefault(u => u.Email == "kevin@ejemplo.com");
                context.Documentos.AddRange(
                    new Documento
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        Titulo = "Protocolos Dionaea muscipula",
                        Descripcion = "Contiene: Protocolo de desinfección, Medio de cultivo inicial, Protocolo de resiembra, enraizamiento y aclimatación.",
                        Categoria = "Protocolos",
                        UrlArchivo = "#", 
                        FechaSubida = DateTime.UtcNow,
                        IdUsuario = admin?.Id ?? ""
                    },
                    new Documento
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        Titulo = "Protocolos Anthurium sp.",
                        Descripcion = "Contiene: Protocolo de introducción (Desinfección, cultivo inicial), multiplicación, enraizamiento y aclimatación.",
                        Categoria = "Protocolos",
                        UrlArchivo = "#", 
                        FechaSubida = DateTime.UtcNow,
                        IdUsuario = admin?.Id ?? ""
                    },
                    new Documento
                    {
                        Id = Guid.NewGuid().ToString("N").Substring(0, 10),
                        Titulo = "Protocolos Chrysanthemum morifolium",
                        Descripcion = "Contiene: Protocolo de desinfección, Medio de cultivo inicial y Condiciones de incubación.",
                        Categoria = "Protocolos",
                        UrlArchivo = "#", 
                        FechaSubida = DateTime.UtcNow,
                        IdUsuario = admin?.Id ?? ""
                    }
                );
                context.SaveChanges();
            }

            if (!context.FasesCultivo.Any())
            {
                context.FasesCultivo.AddRange(
                    new FaseCultivo { 
                        Id = "FAS-69e00a",
NombreFase = "Introduccion" },
                    new FaseCultivo { 
                        Id = "FAS-6d62d6",
NombreFase = "Multiplicacion" },
                    new FaseCultivo { 
                        Id = "FAS-efe0ee",
NombreFase = "Enraizado" },
                    new FaseCultivo { 
                        Id = "FAS-debe5c",
NombreFase = "Aclimatizacion" }
                );
                context.SaveChanges();
            }

            // Tipos de Cultivo
            if (!context.TiposCultivo.Any())
            {
                context.TiposCultivo.AddRange(
                    new TipoCultivo { 
                        Id = "TIP-03edac",
NombreTipo = "In Vitro" },
                    new TipoCultivo { 
                        Id = "TIP-4242ce",
NombreTipo = "Ex Vitro" },
                    new TipoCultivo { 
                        Id = "TIP-2b6647",
NombreTipo = "Semilla" }
                );
                context.SaveChanges();
            }

            // Medios de Cultivo
            if (!context.MediosCultivo.Any())
            {
                context.MediosCultivo.AddRange(
                    new MedioCultivo { 
                        Id = "MED-12f246",
Siglas = "MS", Descripcion = "Murashige & Skoog" },
                    new MedioCultivo { 
                        Id = "MED-4b9d75",
Siglas = "WPM", Descripcion = "Woody Plant Medium" }
                );
                context.SaveChanges();
            }

            // Ubicaciones FÃƒÂ­sicas
            if (!context.UbicacionesFisicas.Any())
            {
                context.UbicacionesFisicas.AddRange(
                    new UbicacionFisica { 
                        Id = "UBI-7897b2",
NombreCuerpo = "Edificio A", NumeroPiso = 1, EstadoUbicacion = "Disponible" },
                    new UbicacionFisica { 
                        Id = "UBI-503d5b",
NombreCuerpo = "Invernadero", NumeroPiso = 1, EstadoUbicacion = "Disponible" }
                );
                context.SaveChanges();
            }

            // Usuarios
            if (!context.Usuarios.Any(u => u.Email == "kevin@ejemplo.com"))
            {
                var rolAdmin = context.Roles.FirstOrDefault(r => r.NombreRol == "Administrador");
                var tipoCedula = context.TiposIdentificacion.FirstOrDefault(t => t.NombreTipo == "CÃƒÂ©dula");
                var generoMasc = context.GenerosUsuarios.FirstOrDefault(g => g.NombreGenero == "Masculino");

                context.Usuarios.Add(
                    new Usuario
                    {

                        Id = "USU-c8bc1b",
Nombres = "Kevin",
                        Apellidos = "Administrador",
                        Email = "kevin@ejemplo.com",
                        ContrasenaHash = SecurityHelper.HashPassword("1224"),
                        IdRol = rolAdmin?.Id ?? "",
                        IdTipoIdentificacion = tipoCedula?.Id ?? "",
                        NumeroIdentificacion = "1001001001",
                        IdGenero = generoMasc?.Id ?? ""
                    }
                );
                context.SaveChanges();
            }

            if (!context.Usuarios.Any(u => u.Email == "kevinU@ejemplo.com"))
            {
                var rolTesista = context.Roles.FirstOrDefault(r => r.NombreRol == "Tesista") ?? context.Roles.First();
                var tipoCedula = context.TiposIdentificacion.FirstOrDefault(t => t.NombreTipo == "CÃƒÂ©dula") ?? context.TiposIdentificacion.First();
                var generoMasc = context.GenerosUsuarios.FirstOrDefault(g => g.NombreGenero == "Masculino") ?? context.GenerosUsuarios.First();

                context.Usuarios.Add(
                    new Usuario
                    {

                        Id = "USU-72c89c",
Nombres = "Kevin",
                        Apellidos = "Tesista",
                        Email = "kevinU@ejemplo.com",
                        ContrasenaHash = SecurityHelper.HashPassword("1224"),
                        IdRol = rolTesista.Id,
                        IdTipoIdentificacion = tipoCedula.Id,
                        NumeroIdentificacion = "1001001002",
                        IdGenero = generoMasc.Id
                    }
                );
                context.SaveChanges();
            }

            

            // Plantas Madre
            var tesista = context.Usuarios.FirstOrDefault(u => u.Email == "kevinU@ejemplo.com");
            var cattleya = context.Especies.First(e => e.NombreCientifico.Contains("Cattleya"));
            if (!context.PlantasMadre.Any(p => p.CodigoAsignado == "PM-CAT-01"))
            {
                context.PlantasMadre.Add(new PlantaMadre
                {

                        Id = "PM-4bc701",
IdEspecie = cattleya.Id,
                    CodigoAsignado = "PM-CAT-01",
                    FechaIntroduccion = DateTime.UtcNow.AddMonths(-3),
                    UrlFotografia = "",
                    EstadoFitosanitario = "Sano",
                    UsuarioId = tesista?.Id
                });
                context.SaveChanges();
            }

            // Proyecto
            if (!context.Proyectos.Any())
            {
                var pmFirst = context.PlantasMadre.First(p => p.CodigoAsignado == "PM-CAT-01");
                context.Proyectos.Add(new Proyecto
                {
                    Id = "PRJ-551a47",
                    IdPlantaMadre = pmFirst.Id,
                    NombreProyecto = "Propagacion de Orquideas Nativas",
                    Descripcion = "Proyecto in vitro.",
                    TipoProyecto = "Investigacion",
                    Estado = "Activo",
                    FechaInicio = DateTime.UtcNow.AddMonths(-6)
                });
                context.SaveChanges();
            }

            if (!context.PlantasMadre.Any(p => p.CodigoAsignado == "PM-CAT-02"))
            {
                context.PlantasMadre.Add(new PlantaMadre
                {

                        Id = "PM-4626c6",
IdEspecie = cattleya.Id,
                    CodigoAsignado = "PM-CAT-02",
                    FechaIntroduccion = DateTime.UtcNow.AddMonths(-2),
                    UrlFotografia = "",
                    EstadoFitosanitario = "Sano",
                    UsuarioId = tesista?.Id
                });
                context.SaveChanges();
            }

            if (!context.PlantasMadre.Any(p => p.CodigoAsignado == "PM-CAT-03"))
            {
                context.PlantasMadre.Add(new PlantaMadre
                {

                        Id = "PM-b5f279",
IdEspecie = cattleya.Id,
                    CodigoAsignado = "PM-CAT-03",
                    FechaIntroduccion = DateTime.UtcNow.AddMonths(-1),
                    UrlFotografia = "",
                    EstadoFitosanitario = "En ObservaciÃƒÂ³n",
                    UsuarioId = tesista?.Id
                });
                context.SaveChanges();
            }

            // Lotes de Cultivo (Muestras/PropagaciÃƒÂ³n)
            if (!context.LotesCultivo.Any())
            {
                var pm1 = context.PlantasMadre.First(p => p.CodigoAsignado == "PM-CAT-01");
                var pm2 = context.PlantasMadre.First(p => p.CodigoAsignado == "PM-CAT-02");
                var medio = context.MediosCultivo.First();
                var proyecto = context.Proyectos.First();
                var ubicacion = context.UbicacionesFisicas.First();
                var fase = context.FasesCultivo.First();
                var tipo = context.TiposCultivo.First();

                context.LotesCultivo.AddRange(
                    new LoteCultivo
                    {

                        Id = "LTC-c9d766",
IdPlantaMadre = pm1.Id,
                        CodigoTrazabilidad = "LOTE-001-CAT",
                        NumeroRepique = 1,
                        FechaSiembra = DateTime.UtcNow.AddDays(-15),
                        IdMedioCultivo = medio.Id,
                        IdProyecto = proyecto.Id,
                        IdUbicacionFisica = ubicacion.Id,
                        IdFaseCultivo = fase.Id,
                        IdTipoCultivo = tipo.Id,
                        UsuarioId = tesista?.Id
                    },
                    new LoteCultivo
                    {

                        Id = "LTC-2033ea",
IdPlantaMadre = pm2.Id,
                        CodigoTrazabilidad = "LOTE-002-CAT",
                        NumeroRepique = 1,
                        FechaSiembra = DateTime.UtcNow.AddDays(-10),
                        IdMedioCultivo = medio.Id,
                        IdProyecto = proyecto.Id,
                        IdUbicacionFisica = ubicacion.Id,
                        IdFaseCultivo = fase.Id,
                        IdTipoCultivo = tipo.Id,
                        UsuarioId = tesista?.Id
                    }
                );
                context.SaveChanges();
            }

            // Muestras Individuales de Ejemplo
            if (!context.Muestras.Any())
            {
                var lote1 = context.LotesCultivo.FirstOrDefault(l => l.CodigoTrazabilidad == "LOTE-001-CAT");
                var lote2 = context.LotesCultivo.FirstOrDefault(l => l.CodigoTrazabilidad == "LOTE-002-CAT");

                if (lote1 != null)
                {
                    for (int i = 1; i <= 6; i++)
                    {
                        context.Muestras.Add(new Muestra
                        {

                        Id = $"MST-001-{i}",
LoteCultivoId = lote1.Id,
                            CodigoMuestra = $"LOTE-001-CAT-0{i}",
                            EstadoBiologico = "IntroducciÃƒÂ³n",
                            EstadoSalud = i == 3 ? "Contaminado" : "Sano",
                            Observaciones = i == 3 ? "Presencia de hongos" : ""
                        });
                    }
                }

                if (lote2 != null)
                {
                    for (int i = 1; i <= 6; i++)
                    {
                        context.Muestras.Add(new Muestra
                        {

                        Id = $"MST-002-{i}",
LoteCultivoId = lote2.Id,
                            CodigoMuestra = $"LOTE-002-CAT-0{i}",
                            EstadoBiologico = "Multiplicacion",
                            EstadoSalud = "Sano"
                        });
                    }
                }
                context.SaveChanges();
            }

            // Equipos
            if (!context.Equipos.Any())
            {
                context.Equipos.Add(new Equipo
                {

                        Id = "EQU-0b9a67",
CodigoInventario = "EQ-001",
                    Nombre = "Autoclave",
                    Marca = "Tuttnauer",
                    Modelo = "2540M",
                    Estado = "Disponible",
                    FechaProximoMantenimiento = DateTime.UtcNow.AddMonths(3)
                });
                context.SaveChanges();
            }

            // Reactivos
            if (!context.Reactivos.Any())
            {
                context.Reactivos.Add(new Reactivo
                {

                        Id = "REA-bf7556",
Nombre = "Agar BacteriolÃƒÂ³gico",
                    StockActual = 500,
                    UnidadMedida = "g",
                    StockMinimo = 100,
                    FechaCaducidad = DateTime.UtcNow.AddYears(2),
                    ProveedorComprador = "Merck"
                });
                context.SaveChanges();
            }
        }
    }
}

