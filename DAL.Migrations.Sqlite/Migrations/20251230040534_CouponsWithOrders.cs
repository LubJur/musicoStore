using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class CouponsWithOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GiftCardId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_GiftCardId",
                table: "Orders",
                column: "GiftCardId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_GiftCards_GiftCardId",
                table: "Orders",
                column: "GiftCardId",
                principalTable: "GiftCards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_GiftCards_GiftCardId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_GiftCardId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "GiftCardId",
                table: "Orders");
        }
    }
}
