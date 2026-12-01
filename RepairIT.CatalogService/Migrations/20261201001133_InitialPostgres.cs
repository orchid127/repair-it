using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RepairIT.CatalogService.Migrations;

/// <inheritdoc />
public partial class _20261201001133_InitialPostgres : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Computers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: true),
                Brand = table.Column<string>(type: "text", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Stock = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Computers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId_Keycloak = table.Column<string>(type: "text", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: true),
                LastName = table.Column<string>(type: "text", nullable: true),
                UserRole = table.Column<int>(type: "integer", nullable: false),
                IsActivated = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Reparations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DateDepot = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateCloture = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Statut = table.Column<int>(type: "integer", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                Montant = table.Column<decimal>(type: "numeric", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                ClientId = table.Column<int>(type: "integer", nullable: false),
                OrdinateurId = table.Column<int>(type: "integer", nullable: false),
                UtilisateurId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reparations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reparations_Computers_OrdinateurId",
                    column: x => x.OrdinateurId,
                    principalTable: "Computers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Reparations_Users_UtilisateurId",
                    column: x => x.UtilisateurId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Reparations_OrdinateurId",
            table: "Reparations",
            column: "OrdinateurId");

        migrationBuilder.CreateIndex(
            name: "IX_Reparations_UtilisateurId",
            table: "Reparations",
            column: "UtilisateurId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Reparations");

        migrationBuilder.DropTable(
            name: "Computers");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
