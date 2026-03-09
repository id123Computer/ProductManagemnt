using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductManagement.Migrations
{
    /// <inheritdoc />
    public partial class ManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_COrders_CustomerID",
                table: "COrders",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_COrders_ProductID",
                table: "COrders",
                column: "ProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_COrders_CProducts_ProductID",
                table: "COrders",
                column: "ProductID",
                principalTable: "CProducts",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_COrders_Customers_CustomerID",
                table: "COrders",
                column: "CustomerID",
                principalTable: "Customers",
                principalColumn: "CustomerID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_COrders_CProducts_ProductID",
                table: "COrders");

            migrationBuilder.DropForeignKey(
                name: "FK_COrders_Customers_CustomerID",
                table: "COrders");

            migrationBuilder.DropIndex(
                name: "IX_COrders_CustomerID",
                table: "COrders");

            migrationBuilder.DropIndex(
                name: "IX_COrders_ProductID",
                table: "COrders");
        }
    }
}
