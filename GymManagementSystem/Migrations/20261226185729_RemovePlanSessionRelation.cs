using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class RemovePlanSessionRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Sessions_sessionID",
                table: "Plans");

            migrationBuilder.DropIndex(
                name: "IX_Plans_sessionID",
                table: "Plans");

            migrationBuilder.DropColumn(
                name: "sessionID",
                table: "Plans");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "sessionID",
                table: "Plans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Plans_sessionID",
                table: "Plans",
                column: "sessionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Sessions_sessionID",
                table: "Plans",
                column: "sessionID",
                principalTable: "Sessions",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
