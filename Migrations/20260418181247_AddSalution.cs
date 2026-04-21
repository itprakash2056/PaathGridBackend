using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaathGridSelfBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddSalution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Salution",
                schema: "MasterSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalutionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalutionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salution", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Salution",
                schema: "MasterSetup");
        }
    }
}
