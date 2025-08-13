using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capa_Datos_Reservas.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEstadoReserva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConfiguracionReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Turno = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    DuracionCitas = table.Column<int>(type: "int", nullable: false),
                    CantidadEstaciones = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Configur__3214EC07BE47F4E5", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Estacion__3214EC077E7B365B", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    Accion = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    Nivel = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Logs__3214EC075F0254D7", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistroUsuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Apellido = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    Cedula = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Correo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Contraseña = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Sexo = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false),
                    Dia = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    Año = table.Column<int>(type: "int", nullable: false),
                    Rol = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Registro__3214EC076AA3A1C2", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReservaCitas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdEstacion = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    Turno = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ReservaC__3214EC07BCC59AFC", x => x.Id);
                    table.ForeignKey(
                        name: "FK__ReservaCi__IdEst__4222D4EF",
                        column: x => x.IdEstacion,
                        principalTable: "Estaciones",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK__ReservaCi__IdUsu__412EB0B6",
                        column: x => x.IdUsuario,
                        principalTable: "RegistroUsuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_Estaciones",
                table: "ConfiguracionReserva",
                column: "CantidadEstaciones");

            migrationBuilder.CreateIndex(
                name: "idx_estacion",
                table: "Estaciones",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "idx_usuarioLogs",
                table: "Logs",
                column: "NombreUsuario");

            migrationBuilder.CreateIndex(
                name: "idx_Nombre",
                table: "RegistroUsuario",
                columns: new[] { "Id", "Correo" });

            migrationBuilder.CreateIndex(
                name: "UQ__Registro__60695A19309A357D",
                table: "RegistroUsuario",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Registro__A961D9D23225BB50",
                table: "RegistroUsuario",
                column: "Contraseña",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Registro__B4ADFE38ADE8AF5C",
                table: "RegistroUsuario",
                column: "Cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_idUsuario_idEstacion",
                table: "ReservaCitas",
                columns: new[] { "IdUsuario", "IdEstacion" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservaCitas_IdEstacion",
                table: "ReservaCitas",
                column: "IdEstacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionReserva");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "ReservaCitas");

            migrationBuilder.DropTable(
                name: "Estaciones");

            migrationBuilder.DropTable(
                name: "RegistroUsuario");
        }
    }
}
