using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MelekProject.API.Migrations
{
    /// <inheritdoc />
    public partial class AutoMigration_20251028_213237 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "melek_b74d");

            migrationBuilder.CreateTable(
                name: "Meleks",
                schema: "melek_b74d",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meleks", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meleks",
                schema: "melek_b74d");
        }
    }
}
