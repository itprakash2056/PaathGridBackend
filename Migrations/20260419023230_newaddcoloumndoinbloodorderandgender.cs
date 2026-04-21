using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaathGridSelfBackend.Migrations
{
    /// <inheritdoc />
    public partial class newaddcoloumndoinbloodorderandgender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                schema: "MasterSetup",
                table: "Gender",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                schema: "MasterSetup",
                table: "BloodGroup",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                schema: "MasterSetup",
                table: "Gender");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                schema: "MasterSetup",
                table: "BloodGroup");
        }
    }
}
