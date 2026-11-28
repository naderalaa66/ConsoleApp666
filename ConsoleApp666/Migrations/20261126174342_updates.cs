using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp666.Migrations
{
    /// <inheritdoc />
    public partial class updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accountss_Branches_BranchId",
                table: "Accountss");

            migrationBuilder.AlterColumn<string>(
                name: "BranchId",
                table: "Accountss",
                type: "nvarchar(50)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)");

            migrationBuilder.AddForeignKey(
                name: "FK_Accountss_Branches_BranchId",
                table: "Accountss",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accountss_Branches_BranchId",
                table: "Accountss");

            migrationBuilder.AlterColumn<string>(
                name: "BranchId",
                table: "Accountss",
                type: "nvarchar(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Accountss_Branches_BranchId",
                table: "Accountss",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
