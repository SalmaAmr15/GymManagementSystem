using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixPhoneCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_phoneConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_phoneConstraint",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "CK_phoneConstraint1",
                table: "Trainers",
                sql: "Len(phone) = 11 AND (phone LIKE '010%' OR phone LIKE '011%' OR phone LIKE '012%' OR phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_phoneConstraint",
                table: "Members",
                sql: "Len(phone) = 11 AND (phone LIKE '010%' OR phone LIKE '011%' OR phone LIKE '012%' OR phone LIKE '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_phoneConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_phoneConstraint",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "CK_phoneConstraint1",
                table: "Trainers",
                sql: "Len(phone) =11 AND Phone LIKE '010%' or Phone LIKE '011%' or Phone LIKE '012%'or Phone LIKE '015%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_phoneConstraint",
                table: "Members",
                sql: "Len(phone) =11 AND Phone LIKE '010%' or Phone LIKE '011%' or Phone LIKE '012%'or Phone LIKE '015%'");
        }
    }
}
