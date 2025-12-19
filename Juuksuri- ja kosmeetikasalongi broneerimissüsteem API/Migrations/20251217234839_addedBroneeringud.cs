using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Juuksuri__ja_kosmeetikasalongi_broneerimissüsteem_API.Migrations
{
    /// <inheritdoc />
    public partial class addedBroneeringud : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Teenuse_nimetus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kirjeldus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kestus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Hind = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefoninumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parool = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    IsWorker = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Broneeringuds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    TootajaId = table.Column<int>(type: "int", nullable: false),
                    Klient_nimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefoninumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Staatus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Broneeringuds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Broneeringuds_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Broneeringuds_Users_TootajaId",
                        column: x => x.TootajaId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TootajaServices",
                columns: table => new
                {
                    TootajaId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TootajaServices", x => new { x.TootajaId, x.ServiceId });
                    table.ForeignKey(
                        name: "FK_TootajaServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TootajaServices_Users_TootajaId",
                        column: x => x.TootajaId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Meeldetuletuseds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BroneeringId = table.Column<int>(type: "int", nullable: false),
                    SendTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meeldetuletuseds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meeldetuletuseds_Broneeringuds_BroneeringId",
                        column: x => x.BroneeringId,
                        principalTable: "Broneeringuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Broneeringuds_ServiceId",
                table: "Broneeringuds",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Broneeringuds_TootajaId",
                table: "Broneeringuds",
                column: "TootajaId");

            migrationBuilder.CreateIndex(
                name: "IX_Meeldetuletuseds_BroneeringId",
                table: "Meeldetuletuseds",
                column: "BroneeringId");

            migrationBuilder.CreateIndex(
                name: "IX_TootajaServices_ServiceId",
                table: "TootajaServices",
                column: "ServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meeldetuletuseds");

            migrationBuilder.DropTable(
                name: "TootajaServices");

            migrationBuilder.DropTable(
                name: "Broneeringuds");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
