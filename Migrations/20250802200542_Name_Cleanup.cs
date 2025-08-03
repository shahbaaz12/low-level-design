using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SplitWise.Migrations
{
    /// <inheritdoc />
    public partial class Name_Cleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Groups_groupId",
                table: "Expenses");

            migrationBuilder.RenameColumn(
                name: "groupId",
                table: "Expenses",
                newName: "GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_groupId",
                table: "Expenses",
                newName: "IX_Expenses_GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Groups_GroupId",
                table: "Expenses",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Groups_GroupId",
                table: "Expenses");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "Expenses",
                newName: "groupId");

            migrationBuilder.RenameIndex(
                name: "IX_Expenses_GroupId",
                table: "Expenses",
                newName: "IX_Expenses_groupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Groups_groupId",
                table: "Expenses",
                column: "groupId",
                principalTable: "Groups",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
