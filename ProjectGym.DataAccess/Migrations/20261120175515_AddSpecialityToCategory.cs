using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectGym.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecialityToCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Speciality",
                table: "Categories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Speciality",
                table: "Categories");
        }
    }
}
