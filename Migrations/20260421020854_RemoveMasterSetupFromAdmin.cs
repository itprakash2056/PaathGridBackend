using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaathGridSelfBackend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMasterSetupFromAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloodGroup",
                schema: "MasterSetup");

            migrationBuilder.DropTable(
                name: "Gender",
                schema: "MasterSetup");

            migrationBuilder.DropTable(
                name: "Salution",
                schema: "MasterSetup");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "MasterSetup");

            migrationBuilder.CreateTable(
                name: "BloodGroup",
                schema: "MasterSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BloodGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BloodGroupDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BloodGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gender",
                schema: "MasterSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    GenderCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenderDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Salution",
                schema: "MasterSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SalutionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalutionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salution", x => x.Id);
                });
        }
    }
}
