using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zoologico.Api.Migrations
{
    /// <inheritdoc />
    public partial class ManualVarcharKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bitacora",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Usuario = table.Column<string>(type: "text", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Accion = table.Column<string>(type: "text", nullable: false),
                    TablaAfectada = table.Column<string>(type: "text", nullable: false),
                    RegistroId = table.Column<string>(type: "text", nullable: false),
                    Detalles = table.Column<string>(type: "text", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "text", nullable: true),
                    EstadoNuevo = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bitacora", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dominios",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreDominio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dominios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CodigoInventario = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Marca = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Modelo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FechaProximoMantenimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FasesCultivo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreFase = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FasesCultivo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GenerosUsuarios",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreGenero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenerosUsuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MediosCultivo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Siglas = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediosCultivo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reactivos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StockActual = table.Column<decimal>(type: "numeric", nullable: false),
                    UnidadMedida = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StockMinimo = table.Column<decimal>(type: "numeric", nullable: false),
                    FechaCaducidad = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProveedorComprador = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reactivos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreRol = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposCultivo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreTipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCultivo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposIdentificacion",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreTipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposIdentificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPlanta",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPlanta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UbicacionesFisicas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreCuerpo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NumeroPiso = table.Column<int>(type: "integer", nullable: false),
                    EstadoUbicacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UbicacionesFisicas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reinos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DominioId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreReino = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reinos_Dominios_DominioId",
                        column: x => x.DominioId,
                        principalTable: "Dominios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombres = table.Column<string>(type: "text", nullable: false),
                    Apellidos = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    ContrasenaHash = table.Column<string>(type: "text", nullable: false),
                    IntentosFallidos = table.Column<int>(type: "integer", nullable: false),
                    CuentaBloqueada = table.Column<bool>(type: "boolean", nullable: true),
                    IdRol = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdTipoIdentificacion = table.Column<string>(type: "character varying(50)", nullable: false),
                    NumeroIdentificacion = table.Column<string>(type: "text", nullable: false),
                    IdGenero = table.Column<string>(type: "character varying(50)", nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_GenerosUsuarios_IdGenero",
                        column: x => x.IdGenero,
                        principalTable: "GenerosUsuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuarios_TiposIdentificacion_IdTipoIdentificacion",
                        column: x => x.IdTipoIdentificacion,
                        principalTable: "TiposIdentificacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Filos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReinoId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreFilo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Filos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Filos_Reinos_ReinoId",
                        column: x => x.ReinoId,
                        principalTable: "Reinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReservasEquipo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdEquipo = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdUsuario = table.Column<string>(type: "character varying(50)", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservasEquipo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservasEquipo_Equipos_IdEquipo",
                        column: x => x.IdEquipo,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservasEquipo_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TareasOperativas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdUsuario = table.Column<string>(type: "character varying(50)", nullable: false),
                    TipoTarea = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaCompletada = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareasOperativas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TareasOperativas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clases",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FiloId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreClase = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clases_Filos_FiloId",
                        column: x => x.FiloId,
                        principalTable: "Filos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ordenes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ClaseId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreOrden = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ordenes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ordenes_Clases_ClaseId",
                        column: x => x.ClaseId,
                        principalTable: "Clases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Familias",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OrdenId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreFamilia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Familias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Familias_Ordenes_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "Ordenes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FamiliaId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreGenero = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Generos_Familias_FamiliaId",
                        column: x => x.FamiliaId,
                        principalTable: "Familias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Especies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GeneroId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreCientifico = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NombreComun = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false),
                    TipoPlantaId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Especies_Generos_GeneroId",
                        column: x => x.GeneroId,
                        principalTable: "Generos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Especies_TiposPlanta_TipoPlantaId",
                        column: x => x.TipoPlantaId,
                        principalTable: "TiposPlanta",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PlantasMadre",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdEspecie = table.Column<string>(type: "character varying(50)", nullable: false),
                    CodigoAsignado = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    FechaIntroduccion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UrlFotografia = table.Column<string>(type: "text", nullable: false),
                    EstadoFitosanitario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TipoExplante = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Origen = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    UsuarioId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BorradoLogico = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantasMadre", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlantasMadre_Especies_IdEspecie",
                        column: x => x.IdEspecie,
                        principalTable: "Especies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlantasMadre_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PermisosAmbientales",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdPlantaMadre = table.Column<string>(type: "character varying(50)", nullable: false),
                    NumeroResolucion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UrlArchivoPdf = table.Column<string>(type: "text", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermisosAmbientales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermisosAmbientales_PlantasMadre_IdPlantaMadre",
                        column: x => x.IdPlantaMadre,
                        principalTable: "PlantasMadre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Proyectos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreProyecto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    TipoProyecto = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IdPlantaMadre = table.Column<string>(type: "character varying(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proyectos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Proyectos_PlantasMadre_IdPlantaMadre",
                        column: x => x.IdPlantaMadre,
                        principalTable: "PlantasMadre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LotesCultivo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdPlantaMadre = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdLotePadre = table.Column<string>(type: "character varying(50)", nullable: true),
                    CodigoTrazabilidad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NumeroRepique = table.Column<int>(type: "integer", nullable: false),
                    CantidadMuestrasInicial = table.Column<int>(type: "integer", nullable: false),
                    FechaSiembra = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdMedioCultivo = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdProyecto = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdUbicacionFisica = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdFaseCultivo = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdTipoCultivo = table.Column<string>(type: "character varying(50)", nullable: false),
                    UsuarioId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotesCultivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_FasesCultivo_IdFaseCultivo",
                        column: x => x.IdFaseCultivo,
                        principalTable: "FasesCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_LotesCultivo_IdLotePadre",
                        column: x => x.IdLotePadre,
                        principalTable: "LotesCultivo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LotesCultivo_MediosCultivo_IdMedioCultivo",
                        column: x => x.IdMedioCultivo,
                        principalTable: "MediosCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_PlantasMadre_IdPlantaMadre",
                        column: x => x.IdPlantaMadre,
                        principalTable: "PlantasMadre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_Proyectos_IdProyecto",
                        column: x => x.IdProyecto,
                        principalTable: "Proyectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_TiposCultivo_IdTipoCultivo",
                        column: x => x.IdTipoCultivo,
                        principalTable: "TiposCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_UbicacionesFisicas_IdUbicacionFisica",
                        column: x => x.IdUbicacionFisica,
                        principalTable: "UbicacionesFisicas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesCultivo_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProyectosUsuarios",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdProyecto = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdUsuario = table.Column<string>(type: "character varying(50)", nullable: false),
                    RolEnProyecto = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProyectosUsuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProyectosUsuarios_Proyectos_IdProyecto",
                        column: x => x.IdProyecto,
                        principalTable: "Proyectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProyectosUsuarios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documentos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UrlArchivo = table.Column<string>(type: "text", nullable: false),
                    FechaSubida = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdUsuario = table.Column<string>(type: "character varying(50)", nullable: false),
                    IdLoteCultivo = table.Column<string>(type: "character varying(50)", nullable: true),
                    IdProyecto = table.Column<string>(type: "character varying(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documentos_LotesCultivo_IdLoteCultivo",
                        column: x => x.IdLoteCultivo,
                        principalTable: "LotesCultivo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Documentos_Proyectos_IdProyecto",
                        column: x => x.IdProyecto,
                        principalTable: "Proyectos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Documentos_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonitoreosFitosanitarios",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdLoteCultivo = table.Column<string>(type: "character varying(50)", nullable: false),
                    FechaEvaluacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NivelFenolizacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NivelContaminacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "text", nullable: false),
                    IdUsuario = table.Column<string>(type: "character varying(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoreosFitosanitarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoreosFitosanitarios_LotesCultivo_IdLoteCultivo",
                        column: x => x.IdLoteCultivo,
                        principalTable: "LotesCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonitoreosFitosanitarios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Muestras",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LoteCultivoId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CodigoMuestra = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EstadoBiologico = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EstadoSalud = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UrlFotografia = table.Column<string>(type: "text", nullable: false),
                    Observaciones = table.Column<string>(type: "text", nullable: false),
                    UltimaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TipoSustrato = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UltimoCambioSustrato = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Muestras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Muestras_LotesCultivo_LoteCultivoId",
                        column: x => x.LoteCultivoId,
                        principalTable: "LotesCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clases_FiloId",
                table: "Clases",
                column: "FiloId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdLoteCultivo",
                table: "Documentos",
                column: "IdLoteCultivo");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdProyecto",
                table: "Documentos",
                column: "IdProyecto");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdUsuario",
                table: "Documentos",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Especies_GeneroId",
                table: "Especies",
                column: "GeneroId");

            migrationBuilder.CreateIndex(
                name: "IX_Especies_TipoPlantaId",
                table: "Especies",
                column: "TipoPlantaId");

            migrationBuilder.CreateIndex(
                name: "IX_Familias_OrdenId",
                table: "Familias",
                column: "OrdenId");

            migrationBuilder.CreateIndex(
                name: "IX_Filos_ReinoId",
                table: "Filos",
                column: "ReinoId");

            migrationBuilder.CreateIndex(
                name: "IX_Generos_FamiliaId",
                table: "Generos",
                column: "FamiliaId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdFaseCultivo",
                table: "LotesCultivo",
                column: "IdFaseCultivo");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdLotePadre",
                table: "LotesCultivo",
                column: "IdLotePadre");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdMedioCultivo",
                table: "LotesCultivo",
                column: "IdMedioCultivo");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdPlantaMadre",
                table: "LotesCultivo",
                column: "IdPlantaMadre");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdProyecto",
                table: "LotesCultivo",
                column: "IdProyecto");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdTipoCultivo",
                table: "LotesCultivo",
                column: "IdTipoCultivo");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_IdUbicacionFisica",
                table: "LotesCultivo",
                column: "IdUbicacionFisica");

            migrationBuilder.CreateIndex(
                name: "IX_LotesCultivo_UsuarioId",
                table: "LotesCultivo",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoreosFitosanitarios_IdLoteCultivo",
                table: "MonitoreosFitosanitarios",
                column: "IdLoteCultivo");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoreosFitosanitarios_IdUsuario",
                table: "MonitoreosFitosanitarios",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Muestras_LoteCultivoId",
                table: "Muestras",
                column: "LoteCultivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Ordenes_ClaseId",
                table: "Ordenes",
                column: "ClaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PermisosAmbientales_IdPlantaMadre",
                table: "PermisosAmbientales",
                column: "IdPlantaMadre");

            migrationBuilder.CreateIndex(
                name: "IX_PlantasMadre_IdEspecie",
                table: "PlantasMadre",
                column: "IdEspecie");

            migrationBuilder.CreateIndex(
                name: "IX_PlantasMadre_UsuarioId",
                table: "PlantasMadre",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Proyectos_IdPlantaMadre",
                table: "Proyectos",
                column: "IdPlantaMadre");

            migrationBuilder.CreateIndex(
                name: "IX_ProyectosUsuarios_IdProyecto",
                table: "ProyectosUsuarios",
                column: "IdProyecto");

            migrationBuilder.CreateIndex(
                name: "IX_ProyectosUsuarios_IdUsuario",
                table: "ProyectosUsuarios",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Reinos_DominioId",
                table: "Reinos",
                column: "DominioId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasEquipo_IdEquipo",
                table: "ReservasEquipo",
                column: "IdEquipo");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasEquipo_IdUsuario",
                table: "ReservasEquipo",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_TareasOperativas_IdUsuario",
                table: "TareasOperativas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdGenero",
                table: "Usuarios",
                column: "IdGenero");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdRol",
                table: "Usuarios",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdTipoIdentificacion",
                table: "Usuarios",
                column: "IdTipoIdentificacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bitacora");

            migrationBuilder.DropTable(
                name: "Documentos");

            migrationBuilder.DropTable(
                name: "MonitoreosFitosanitarios");

            migrationBuilder.DropTable(
                name: "Muestras");

            migrationBuilder.DropTable(
                name: "PermisosAmbientales");

            migrationBuilder.DropTable(
                name: "ProyectosUsuarios");

            migrationBuilder.DropTable(
                name: "Reactivos");

            migrationBuilder.DropTable(
                name: "ReservasEquipo");

            migrationBuilder.DropTable(
                name: "TareasOperativas");

            migrationBuilder.DropTable(
                name: "LotesCultivo");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "FasesCultivo");

            migrationBuilder.DropTable(
                name: "MediosCultivo");

            migrationBuilder.DropTable(
                name: "Proyectos");

            migrationBuilder.DropTable(
                name: "TiposCultivo");

            migrationBuilder.DropTable(
                name: "UbicacionesFisicas");

            migrationBuilder.DropTable(
                name: "PlantasMadre");

            migrationBuilder.DropTable(
                name: "Especies");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Generos");

            migrationBuilder.DropTable(
                name: "TiposPlanta");

            migrationBuilder.DropTable(
                name: "GenerosUsuarios");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "TiposIdentificacion");

            migrationBuilder.DropTable(
                name: "Familias");

            migrationBuilder.DropTable(
                name: "Ordenes");

            migrationBuilder.DropTable(
                name: "Clases");

            migrationBuilder.DropTable(
                name: "Filos");

            migrationBuilder.DropTable(
                name: "Reinos");

            migrationBuilder.DropTable(
                name: "Dominios");
        }
    }
}
