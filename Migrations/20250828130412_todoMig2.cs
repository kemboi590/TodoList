using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoList.Migrations
{
    /// <inheritdoc />
    public partial class todoMig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todos_Users_UserId",
                table: "Todos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Todos",
                table: "Todos");

            migrationBuilder.EnsureSchema(
                name: "todo");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "UserTable",
                newSchema: "todo");

            migrationBuilder.RenameTable(
                name: "Todos",
                newName: "TodoTable",
                newSchema: "todo");

            migrationBuilder.RenameColumn(
                name: "LastName",
                schema: "todo",
                table: "UserTable",
                newName: "LName");

            migrationBuilder.RenameColumn(
                name: "Description",
                schema: "todo",
                table: "TodoTable",
                newName: "ShortDescription");

            migrationBuilder.RenameIndex(
                name: "IX_Todos_UserId",
                schema: "todo",
                table: "TodoTable",
                newName: "IX_TodoTable_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "LName",
                schema: "todo",
                table: "UserTable",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "todo",
                table: "UserTable",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ShortDescription",
                schema: "todo",
                table: "TodoTable",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserTable",
                schema: "todo",
                table: "UserTable",
                column: "UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTable",
                schema: "todo",
                table: "TodoTable",
                column: "TodoId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTable_Email",
                schema: "todo",
                table: "UserTable",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTable_UserTable_UserId",
                schema: "todo",
                table: "TodoTable",
                column: "UserId",
                principalSchema: "todo",
                principalTable: "UserTable",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTable_UserTable_UserId",
                schema: "todo",
                table: "TodoTable");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserTable",
                schema: "todo",
                table: "UserTable");

            migrationBuilder.DropIndex(
                name: "IX_UserTable_Email",
                schema: "todo",
                table: "UserTable");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTable",
                schema: "todo",
                table: "TodoTable");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "todo",
                table: "UserTable");

            migrationBuilder.RenameTable(
                name: "UserTable",
                schema: "todo",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "TodoTable",
                schema: "todo",
                newName: "Todos");

            migrationBuilder.RenameColumn(
                name: "LName",
                table: "Users",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "Todos",
                newName: "Description");

            migrationBuilder.RenameIndex(
                name: "IX_TodoTable_UserId",
                table: "Todos",
                newName: "IX_Todos_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Todos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Todos",
                table: "Todos",
                column: "TodoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_Users_UserId",
                table: "Todos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
