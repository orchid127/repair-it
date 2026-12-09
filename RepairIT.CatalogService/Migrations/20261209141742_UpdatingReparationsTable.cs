using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairIT.CatalogService.Migrations
{
    /// <inheritdoc />
    public partial class UpdatingReparationsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Computers_OrdinateurId",
                table: "Reparations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Customers_ClientId",
                table: "Reparations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Users_UtilisateurId",
                table: "Reparations");

            migrationBuilder.RenameColumn(
                name: "UtilisateurId",
                table: "Reparations",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Statut",
                table: "Reparations",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "OrdinateurId",
                table: "Reparations",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "Montant",
                table: "Reparations",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "DateDepot",
                table: "Reparations",
                newName: "DropOffDate");

            migrationBuilder.RenameColumn(
                name: "DateCloture",
                table: "Reparations",
                newName: "CompletionDate");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "Reparations",
                newName: "ComputerId");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_UtilisateurId",
                table: "Reparations",
                newName: "IX_Reparations_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_OrdinateurId",
                table: "Reparations",
                newName: "IX_Reparations_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_ClientId",
                table: "Reparations",
                newName: "IX_Reparations_ComputerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Computers_ComputerId",
                table: "Reparations",
                column: "ComputerId",
                principalTable: "Computers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Customers_CustomerId",
                table: "Reparations",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Users_UserId",
                table: "Reparations",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Computers_ComputerId",
                table: "Reparations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Customers_CustomerId",
                table: "Reparations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Users_UserId",
                table: "Reparations");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Reparations",
                newName: "UtilisateurId");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Reparations",
                newName: "Statut");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Reparations",
                newName: "Montant");

            migrationBuilder.RenameColumn(
                name: "DropOffDate",
                table: "Reparations",
                newName: "DateDepot");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "Reparations",
                newName: "OrdinateurId");

            migrationBuilder.RenameColumn(
                name: "ComputerId",
                table: "Reparations",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "CompletionDate",
                table: "Reparations",
                newName: "DateCloture");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_UserId",
                table: "Reparations",
                newName: "IX_Reparations_UtilisateurId");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_CustomerId",
                table: "Reparations",
                newName: "IX_Reparations_OrdinateurId");

            migrationBuilder.RenameIndex(
                name: "IX_Reparations_ComputerId",
                table: "Reparations",
                newName: "IX_Reparations_ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Computers_OrdinateurId",
                table: "Reparations",
                column: "OrdinateurId",
                principalTable: "Computers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Customers_ClientId",
                table: "Reparations",
                column: "ClientId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Users_UtilisateurId",
                table: "Reparations",
                column: "UtilisateurId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
