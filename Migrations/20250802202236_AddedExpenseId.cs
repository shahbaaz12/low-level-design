using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SplitWise.Migrations
{
    /// <inheritdoc />
    public partial class AddedExpenseId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserExpenses_Expenses_ExpenseId",
                table: "UserExpenses");

            migrationBuilder.DropForeignKey(
                name: "FK_UserExpenses_Users_UserId",
                table: "UserExpenses");

            migrationBuilder.AddForeignKey(
                name: "FK_UserExpenses_Expenses_ExpenseId",
                table: "UserExpenses",
                column: "ExpenseId",
                principalTable: "Expenses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserExpenses_Users_UserId",
                table: "UserExpenses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserExpenses_Expenses_ExpenseId",
                table: "UserExpenses");

            migrationBuilder.DropForeignKey(
                name: "FK_UserExpenses_Users_UserId",
                table: "UserExpenses");

            migrationBuilder.AddForeignKey(
                name: "FK_UserExpenses_Expenses_ExpenseId",
                table: "UserExpenses",
                column: "ExpenseId",
                principalTable: "Expenses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserExpenses_Users_UserId",
                table: "UserExpenses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
