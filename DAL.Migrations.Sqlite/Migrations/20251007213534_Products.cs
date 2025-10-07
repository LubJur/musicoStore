using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class Products : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sku = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    PriceCents = table.Column<long>(type: "INTEGER", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    ManufacturerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Manufacturers_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 7, 16, 16, 31, 319, DateTimeKind.Local).AddTicks(1638));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 7, 6, 15, 36, 588, DateTimeKind.Local).AddTicks(5984));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 7, 14, 17, 44, 603, DateTimeKind.Local).AddTicks(9064));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 7, 6, 22, 25, 250, DateTimeKind.Local).AddTicks(9618));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 7, 23, 16, 0, 283, DateTimeKind.Local).AddTicks(7116));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 7, 6, 11, 45, 76, DateTimeKind.Local).AddTicks(8324));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 7, 8, 39, 32, 642, DateTimeKind.Local).AddTicks(5006));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 7, 8, 40, 7, 536, DateTimeKind.Local).AddTicks(2183));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 7, 19, 56, 29, 894, DateTimeKind.Local).AddTicks(7145));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 7, 16, 14, 37, 423, DateTimeKind.Local).AddTicks(440));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 10, 7, 15, 23, 50, 60, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Anguilla", new DateTime(2025, 10, 7, 9, 33, 43, 786, DateTimeKind.Local).AddTicks(3691), "Harris Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Moldova", new DateTime(2025, 10, 7, 17, 1, 41, 879, DateTimeKind.Local).AddTicks(5284), "Wunsch LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Uruguay", new DateTime(2025, 10, 7, 12, 17, 8, 537, DateTimeKind.Local).AddTicks(2945), "Schmitt, Abshire and Sanford" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Luxembourg", new DateTime(2025, 10, 7, 3, 36, 33, 772, DateTimeKind.Local).AddTicks(149), "Kris Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Sweden", new DateTime(2025, 10, 7, 22, 39, 7, 571, DateTimeKind.Local).AddTicks(1914), "Leannon Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Bahamas", new DateTime(2025, 10, 7, 3, 44, 36, 261, DateTimeKind.Local).AddTicks(6830), "Kuhic Inc" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Virgin Islands, U.S.", new DateTime(2025, 10, 7, 2, 38, 14, 766, DateTimeKind.Local).AddTicks(5915), "Adams - Emard" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Isle of Man", new DateTime(2025, 10, 7, 15, 47, 4, 179, DateTimeKind.Local).AddTicks(2951), "Kiehn - Hartmann" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Saint Vincent and the Grenadines", new DateTime(2025, 10, 7, 10, 21, 28, 529, DateTimeKind.Local).AddTicks(8579), "Huel Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Iceland", new DateTime(2025, 10, 7, 9, 34, 9, 812, DateTimeKind.Local).AddTicks(4001), "Feil, Rutherford and Schamberger" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[,]
                {
                    { 1, 9, new DateTime(2025, 10, 7, 7, 25, 29, 465, DateTimeKind.Local).AddTicks(3605), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 3, "Practical Fresh Towels", 7990L, "8801484555473", 63 },
                    { 2, 3, new DateTime(2025, 10, 7, 20, 5, 18, 576, DateTimeKind.Local).AddTicks(5483), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 6, "Practical Frozen Bacon", 1758L, "8602197361012", 51 },
                    { 3, 10, new DateTime(2025, 10, 7, 2, 19, 43, 870, DateTimeKind.Local).AddTicks(9191), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 1, "Generic Steel Chicken", 9351L, "8237941565080", 12 },
                    { 4, 6, new DateTime(2025, 10, 7, 15, 36, 50, 367, DateTimeKind.Local).AddTicks(6388), "The automobile layout consists of a front-engine design, with transaxle-type transmissions mounted at the rear of the engine and four wheel drive", 7, "Refined Soft Mouse", 9939L, "8336161652898", 45 },
                    { 5, 2, new DateTime(2025, 10, 7, 19, 1, 24, 734, DateTimeKind.Local).AddTicks(5069), "The Football Is Good For Training And Recreational Purposes", 10, "Sleek Rubber Bacon", 178L, "0603923535729", 84 },
                    { 6, 4, new DateTime(2025, 10, 7, 4, 18, 3, 344, DateTimeKind.Local).AddTicks(6819), "The Apollotech B340 is an affordable wireless mouse with reliable connectivity, 12 months battery life and modern design", 4, "Licensed Steel Pizza", 8110L, "1229696341320", 73 },
                    { 7, 5, new DateTime(2025, 10, 7, 19, 24, 7, 496, DateTimeKind.Local).AddTicks(7098), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 8, "Fantastic Soft Keyboard", 9394L, "1706596633651", 40 },
                    { 8, 4, new DateTime(2025, 10, 7, 15, 24, 47, 963, DateTimeKind.Local).AddTicks(2145), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 2, "Incredible Metal Mouse", 9692L, "9430121686431", 56 },
                    { 9, 7, new DateTime(2025, 10, 7, 23, 13, 8, 180, DateTimeKind.Local).AddTicks(772), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 8, "Tasty Steel Chicken", 1710L, "1766483598005", 29 },
                    { 10, 5, new DateTime(2025, 10, 7, 13, 19, 37, 730, DateTimeKind.Local).AddTicks(9332), "The Nagasaki Lander is the trademarked name of several series of Nagasaki sport bikes, that started with the 1984 ABC800J", 7, "Licensed Granite Chair", 8637L, "4722298603362", 66 },
                    { 11, 5, new DateTime(2025, 10, 7, 6, 9, 8, 649, DateTimeKind.Local).AddTicks(166), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 5, "Incredible Soft Computer", 6768L, "9732772475151", 100 },
                    { 12, 11, new DateTime(2025, 10, 7, 18, 29, 56, 254, DateTimeKind.Local).AddTicks(9082), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 10, "Unbranded Granite Sausages", 4701L, "8573436027474", 97 },
                    { 13, 10, new DateTime(2025, 10, 7, 11, 55, 22, 179, DateTimeKind.Local).AddTicks(6097), "The automobile layout consists of a front-engine design, with transaxle-type transmissions mounted at the rear of the engine and four wheel drive", 7, "Rustic Rubber Mouse", 720L, "3710816295435", 28 },
                    { 14, 4, new DateTime(2025, 10, 7, 17, 38, 25, 957, DateTimeKind.Local).AddTicks(5760), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 7, "Sleek Rubber Shirt", 5796L, "5878720457795", 77 },
                    { 15, 3, new DateTime(2025, 10, 7, 7, 58, 12, 736, DateTimeKind.Local).AddTicks(7503), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 4, "Rustic Frozen Cheese", 7613L, "2194736302694", 85 },
                    { 16, 5, new DateTime(2025, 10, 7, 20, 33, 0, 750, DateTimeKind.Local).AddTicks(2752), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 8, "Tasty Rubber Cheese", 2690L, "4774445955367", 70 },
                    { 17, 11, new DateTime(2025, 10, 7, 1, 22, 48, 682, DateTimeKind.Local).AddTicks(3278), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 3, "Licensed Plastic Mouse", 8485L, "4409989205134", 40 },
                    { 18, 5, new DateTime(2025, 10, 7, 15, 8, 34, 427, DateTimeKind.Local).AddTicks(3766), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 7, "Unbranded Wooden Gloves", 9720L, "4633141672124", 30 },
                    { 19, 8, new DateTime(2025, 10, 7, 11, 3, 47, 217, DateTimeKind.Local).AddTicks(6803), "The beautiful range of Apple Naturalé that has an exciting mix of natural ingredients. With the Goodness of 100% Natural Ingredients", 8, "Handcrafted Rubber Cheese", 9886L, "4022643445921", 85 },
                    { 20, 1, new DateTime(2025, 10, 7, 5, 59, 49, 302, DateTimeKind.Local).AddTicks(3975), "The Football Is Good For Training And Recreational Purposes", 1, "Incredible Soft Soap", 9758L, "3390380658258", 57 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 7, 1, 30, 43, 32, DateTimeKind.Local).AddTicks(3517));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 4, 16, 17, 116, DateTimeKind.Local).AddTicks(6454), "Merle.Lakin@yahoo.com", "Merle", 0, "Lakin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 9, 11, 48, 850, DateTimeKind.Local).AddTicks(1722), "Richard.Wuckert@gmail.com", "Richard", 1, "Wuckert" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 9, 40, 30, 269, DateTimeKind.Local).AddTicks(6309), "Victoria_Satterfield67@gmail.com", "Victoria", "Satterfield" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 9, 22, 15, 770, DateTimeKind.Local).AddTicks(467), "Irene38@yahoo.com", "Irene", 1, "Kiehn" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 9, 25, 16, 313, DateTimeKind.Local).AddTicks(7519), "Josephine.Schaefer79@yahoo.com", "Josephine", "Schaefer" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 10, 23, 45, 194, DateTimeKind.Local).AddTicks(9627), "Ora52@yahoo.com", "Ora", "Mante" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 7, 5, 49, 598, DateTimeKind.Local).AddTicks(8486), "Willis.Thiel@yahoo.com", "Willis", 0, "Thiel" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 6, 45, 35, 474, DateTimeKind.Local).AddTicks(6935), "Gilbert.Roberts58@hotmail.com", "Gilbert", 1, "Roberts" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { 10, new DateTime(2025, 10, 7, 2, 39, 23, 707, DateTimeKind.Local).AddTicks(3686), "Trevor_Reinger@hotmail.com", "Trevor", 1, "Reinger" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ManufacturerId",
                table: "Products",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Bahrain", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anderson - Schaden" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Zimbabwe", new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Little LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "French Guiana", new DateTime(2025, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Johnson LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Saint Barthelemy", new DateTime(2025, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schowalter LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Fiji", new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nicolas - Reinger" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Maldives", new DateTime(2025, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schmitt LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Swaziland", new DateTime(2025, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Simonis - Hartmann" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Hong Kong", new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Feil LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "French Southern Territories", new DateTime(2025, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Greenfelder - Cremin" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Comoros", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Schumm Inc" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "June.Bahringer@gmail.com", "June", 1, "Bahringer" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Henrietta_Wintheiser24@gmail.com", "Henrietta", 0, "Wintheiser" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amber.Lockman78@hotmail.com", "Amber", "Lockman" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nicolas57@hotmail.com", "Nicolas", 0, "Marks" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bernard49@hotmail.com", "Bernard", "Turner" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Name", "Surname" },
                values: new object[] { new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cecilia.Hegmann@hotmail.com", "Cecilia", "Hegmann" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bernard32@yahoo.com", "Bernard", 1, "Brakus" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Name", "Role", "Surname" },
                values: new object[] { new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sylvia73@hotmail.com", "Sylvia", 0, "Schumm" });
        }
    }
}
