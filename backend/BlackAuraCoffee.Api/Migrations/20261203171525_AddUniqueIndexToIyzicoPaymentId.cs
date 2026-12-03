using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlackAuraCoffee.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToIyzicoPaymentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IyzicoPaymentId",
                table: "Payments",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_IyzicoPaymentId",
                table: "Payments",
                column: "IyzicoPaymentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_IyzicoPaymentId",
                table: "Payments");

            migrationBuilder.AlterColumn<string>(
                name: "IyzicoPaymentId",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
