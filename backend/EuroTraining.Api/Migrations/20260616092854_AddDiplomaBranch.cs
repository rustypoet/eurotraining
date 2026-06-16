using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EuroTraining.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDiplomaBranch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "diplomas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_diplomas_BranchId",
                table: "diplomas",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_diplomas_branches_BranchId",
                table: "diplomas",
                column: "BranchId",
                principalTable: "branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_diplomas_branches_BranchId",
                table: "diplomas");

            migrationBuilder.DropIndex(
                name: "IX_diplomas_BranchId",
                table: "diplomas");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "diplomas");
        }
    }
}
