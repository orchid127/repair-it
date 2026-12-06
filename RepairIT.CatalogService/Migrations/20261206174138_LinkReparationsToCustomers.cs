using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairIT.CatalogService.Migrations
{
    /// <inheritdoc />
    public partial class LinkReparationsToCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Reparations_ClientId",
                table: "Reparations",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparations_Customers_ClientId",
                table: "Reparations",
                column: "ClientId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparations_Customers_ClientId",
                table: "Reparations");

            migrationBuilder.DropIndex(
                name: "IX_Reparations_ClientId",
                table: "Reparations");
        }
    }
}
