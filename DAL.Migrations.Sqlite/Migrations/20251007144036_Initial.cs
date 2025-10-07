using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Surname = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Electric Guitars" },
                    { 2, new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Acoustic Guitars" },
                    { 3, new DateTime(2025, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bass Guitars" },
                    { 4, new DateTime(2025, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drum Kits" },
                    { 5, new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Digital Pianos" },
                    { 6, new DateTime(2025, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Synthesizers" },
                    { 7, new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Audio Interfaces" },
                    { 8, new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Microphones" },
                    { 9, new DateTime(2025, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Headphones" },
                    { 10, new DateTime(2025, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mixers" },
                    { 11, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Speakers" }
                });

            migrationBuilder.InsertData(
                table: "Manufacturers",
                columns: new[] { "Id", "Country", "Created", "Name" },
                values: new object[,]
                {
                    { 1, "Bahrain", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anderson - Schaden" },
                    { 2, "Zimbabwe", new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Little LLC" },
                    { 3, "French Guiana", new DateTime(2025, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Johnson LLC" },
                    { 4, "Saint Barthelemy", new DateTime(2025, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schowalter LLC" },
                    { 5, "Fiji", new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nicolas - Reinger" },
                    { 6, "Maldives", new DateTime(2025, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schmitt LLC" },
                    { 7, "Swaziland", new DateTime(2025, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Simonis - Hartmann" },
                    { 8, "Hong Kong", new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Feil LLC" },
                    { 9, "French Southern Territories", new DateTime(2025, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Greenfelder - Cremin" },
                    { 10, "Comoros", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schumm Inc" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "Name", "Role", "Surname" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rogelio_Hamill@hotmail.com", "Rogelio", 0, "Hamill" },
                    { 2, new DateTime(2025, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "June.Bahringer@gmail.com", "June", 1, "Bahringer" },
                    { 3, new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Henrietta_Wintheiser24@gmail.com", "Henrietta", 0, "Wintheiser" },
                    { 4, new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amber.Lockman78@hotmail.com", "Amber", 1, "Lockman" },
                    { 5, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nicolas57@hotmail.com", "Nicolas", 0, "Marks" },
                    { 6, new DateTime(2025, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bernard49@hotmail.com", "Bernard", 1, "Turner" },
                    { 7, new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cecilia.Hegmann@hotmail.com", "Cecilia", 0, "Hegmann" },
                    { 8, new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bernard32@yahoo.com", "Bernard", 1, "Brakus" },
                    { 9, new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sylvia73@hotmail.com", "Sylvia", 0, "Schumm" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Manufacturers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
