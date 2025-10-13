using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class NonDetSeeder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 9, 16, 40, 57, 509, DateTimeKind.Utc).AddTicks(2759));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 9, 6, 40, 2, 778, DateTimeKind.Utc).AddTicks(6501));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 9, 14, 42, 10, 793, DateTimeKind.Utc).AddTicks(9552));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 9, 6, 46, 51, 441, DateTimeKind.Utc).AddTicks(82));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 9, 23, 40, 26, 473, DateTimeKind.Utc).AddTicks(7556));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 9, 6, 36, 11, 266, DateTimeKind.Utc).AddTicks(8500));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 3, 58, 832, DateTimeKind.Utc).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 4, 33, 726, DateTimeKind.Utc).AddTicks(2312));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 9, 20, 20, 56, 84, DateTimeKind.Utc).AddTicks(7251));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 9, 16, 39, 3, 613, DateTimeKind.Utc).AddTicks(520));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 9, 15, 48, 16, 250, DateTimeKind.Utc).AddTicks(4607));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 58, 9, 976, DateTimeKind.Utc).AddTicks(175));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 9, 22, 31, 35, 725, DateTimeKind.Utc).AddTicks(2880));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 9, 16, 4, 29, 904, DateTimeKind.Utc).AddTicks(1219));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 9, 4, 37, 54, 941, DateTimeKind.Utc).AddTicks(1452));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 9, 23, 19, 4, 821, DateTimeKind.Utc).AddTicks(3625));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 9, 17, 26, 8, 68, DateTimeKind.Utc).AddTicks(4635));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 9, 23, 50, 36, 416, DateTimeKind.Utc).AddTicks(9774));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 9, 0, 26, 5, 857, DateTimeKind.Utc).AddTicks(7315));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 9, 8, 18, 0, 687, DateTimeKind.Utc).AddTicks(6277));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 10, 9, 10, 5, 35, 675, DateTimeKind.Utc).AddTicks(8332));

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Uruguay", new DateTime(2025, 10, 9, 12, 41, 34, 726, DateTimeKind.Utc).AddTicks(593), "Schmitt, Abshire and Sanford" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Luxembourg", new DateTime(2025, 10, 9, 4, 0, 59, 960, DateTimeKind.Utc).AddTicks(7222), "Kris Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Sweden", new DateTime(2025, 10, 9, 23, 3, 33, 759, DateTimeKind.Utc).AddTicks(8663), "Leannon Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Bahamas", new DateTime(2025, 10, 9, 4, 9, 2, 450, DateTimeKind.Utc).AddTicks(3202), "Kuhic Inc" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Virgin Islands, U.S.", new DateTime(2025, 10, 9, 3, 2, 40, 955, DateTimeKind.Utc).AddTicks(1973), "Adams - Emard" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Isle of Man", new DateTime(2025, 10, 9, 16, 11, 30, 367, DateTimeKind.Utc).AddTicks(8644), "Kiehn - Hartmann" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Saint Vincent and the Grenadines", new DateTime(2025, 10, 9, 10, 45, 54, 718, DateTimeKind.Utc).AddTicks(3962), "Huel Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Iceland", new DateTime(2025, 10, 9, 9, 58, 36, 0, DateTimeKind.Utc).AddTicks(9015), "Feil, Rutherford and Schamberger" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Sierra Leone", new DateTime(2025, 10, 9, 7, 49, 55, 653, DateTimeKind.Utc).AddTicks(3146), "Shanahan - Little" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Somalia", new DateTime(2025, 10, 9, 4, 30, 31, 851, DateTimeKind.Utc).AddTicks(2530), "Dach and Sons" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 9, 12, 6, 1, 194, DateTimeKind.Utc).AddTicks(1183), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 2, "Sleek Granite Soap", 78L, "4777627149882", 27 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 9, 6, 52, 53, 209, DateTimeKind.Utc).AddTicks(9172), "New ABC 13 9370, 13.3, 5th Gen CoreA5-8250U, 8GB RAM, 256GB SSD, power UHD Graphics, OS 10 Home, OS Office A & J 2016", 10, "Incredible Metal Mouse", 3434L, "0161552860785", 79 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 7, new DateTime(2025, 10, 9, 20, 29, 42, 8, DateTimeKind.Utc).AddTicks(4066), "The Apollotech B340 is an affordable wireless mouse with reliable connectivity, 12 months battery life and modern design", 2, "Awesome Rubber Hat", 3566L, "0879108387180", 61 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 9, 21, 16, 30, 928, DateTimeKind.Utc).AddTicks(6781), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 10, "Handcrafted Granite Ball", 170L, "8919464155701", 32 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 9, 14, 45, 1, 935, DateTimeKind.Utc).AddTicks(105), "The slim & simple Maple Gaming Keyboard from Dev Byte comes with a sleek body and 7- Color RGB LED Back-lighting for smart functionality", 7, "Awesome Cotton Towels", 2368L, "7250891880813", 96 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 9, 7, 41, 50, 324, DateTimeKind.Utc).AddTicks(3033), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 6, "Fantastic Cotton Keyboard", 863L, "3238732137115", 64 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 9, 9, 19, 45, 713, DateTimeKind.Utc).AddTicks(9222), "The Apollotech B340 is an affordable wireless mouse with reliable connectivity, 12 months battery life and modern design", 2, "Handcrafted Plastic Shirt", 3609L, "6599473327195", 5 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 10, new DateTime(2025, 10, 9, 21, 20, 46, 482, DateTimeKind.Utc).AddTicks(4319), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 5, "Handcrafted Fresh Tuna", 6707L, "4379513090614", 68 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 9, 16, 15, 35, 841, DateTimeKind.Utc).AddTicks(855), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 3, "Awesome Frozen Pizza", 2635L, "0091275475044", 23 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 9, new DateTime(2025, 10, 9, 3, 46, 3, 234, DateTimeKind.Utc).AddTicks(628), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 8, "Generic Steel Gloves", 3489L, "3648663737092", 28 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CategoryId", "Created", "Description", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 4, new DateTime(2025, 10, 9, 17, 36, 41, 653, DateTimeKind.Utc).AddTicks(5607), "The Football Is Good For Training And Recreational Purposes", "Practical Soft Soap", 7486L, "1566944294985", 38 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 9, 8, 39, 49, 705, DateTimeKind.Utc).AddTicks(3923), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 9, "Small Concrete Chicken", 1387L, "4794999415230", 7 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 9, 8, 12, 44, 925, DateTimeKind.Utc).AddTicks(3893), "The beautiful range of Apple Naturalé that has an exciting mix of natural ingredients. With the Goodness of 100% Natural Ingredients", 8, "Gorgeous Frozen Hat", 7619L, "4310268246352", 86 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 9, 23, 7, 49, 474, DateTimeKind.Utc).AddTicks(698), "New ABC 13 9370, 13.3, 5th Gen CoreA5-8250U, 8GB RAM, 256GB SSD, power UHD Graphics, OS 10 Home, OS Office A & J 2016", 8, "Sleek Granite Fish", 10000L, "7975763619727", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CategoryId", "Created", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 6, new DateTime(2025, 10, 9, 7, 47, 52, 663, DateTimeKind.Utc).AddTicks(2756), 5, "Incredible Steel Bike", 7049L, "6987832196740", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 10, new DateTime(2025, 10, 9, 11, 37, 26, 147, DateTimeKind.Utc).AddTicks(7370), "The Nagasaki Lander is the trademarked name of several series of Nagasaki sport bikes, that started with the 1984 ABC800J", 10, "Tasty Rubber Soap", 480L, "3662774983148", 96 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 6, new DateTime(2025, 10, 9, 1, 54, 22, 449, DateTimeKind.Utc).AddTicks(6045), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 2, "Intelligent Wooden Hat", 3109L, "1398329391343", 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "Description", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { new DateTime(2025, 10, 9, 20, 23, 23, 287, DateTimeKind.Utc).AddTicks(3466), "Ergonomic executive chair upholstered in bonded black leather and PVC padded seat and back for all-day comfort and support", "Generic Soft Mouse", 2300L, "1269364565740", 28 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 10, new DateTime(2025, 10, 9, 16, 45, 6, 310, DateTimeKind.Utc).AddTicks(4210), "The slim & simple Maple Gaming Keyboard from Dev Byte comes with a sleek body and 7- Color RGB LED Back-lighting for smart functionality", 4, "Practical Cotton Towels", 9690L, "9289876737635", 10 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 9, 21, 39, 37, 903, DateTimeKind.Utc).AddTicks(4531), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 8, "Generic Granite Bacon", 2685L, "2559500508137", 5 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 9, 1, 55, 9, 227, DateTimeKind.Utc).AddTicks(4638));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 9, 4, 40, 43, 309, DateTimeKind.Utc).AddTicks(914));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 36, 15, 42, DateTimeKind.Utc).AddTicks(910));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 9, 10, 4, 56, 461, DateTimeKind.Utc).AddTicks(4009));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 46, 41, 961, DateTimeKind.Utc).AddTicks(6038));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 9, 9, 49, 42, 505, DateTimeKind.Utc).AddTicks(221));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 9, 10, 48, 11, 386, DateTimeKind.Utc).AddTicks(115));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 9, 7, 30, 15, 789, DateTimeKind.Utc).AddTicks(7077));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 9, 7, 10, 1, 665, DateTimeKind.Utc).AddTicks(4135));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 9, 3, 3, 49, 897, DateTimeKind.Utc).AddTicks(9334));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2360));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2530));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2550));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2550));

            migrationBuilder.UpdateData(
                table: "Cart",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 35, 12, 212, DateTimeKind.Local).AddTicks(2550));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 11, 17, 16, 9, 721, DateTimeKind.Local).AddTicks(6319));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 11, 7, 15, 14, 991, DateTimeKind.Local).AddTicks(211));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 11, 15, 17, 23, 6, DateTimeKind.Local).AddTicks(3272));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 11, 7, 22, 3, 653, DateTimeKind.Local).AddTicks(3802));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 12, 0, 15, 38, 686, DateTimeKind.Local).AddTicks(1286));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 11, 7, 11, 23, 479, DateTimeKind.Local).AddTicks(2230));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 11, 9, 39, 11, 44, DateTimeKind.Local).AddTicks(8898));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 11, 9, 39, 45, 938, DateTimeKind.Local).AddTicks(6052));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 11, 20, 56, 8, 297, DateTimeKind.Local).AddTicks(991));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 11, 17, 14, 15, 825, DateTimeKind.Local).AddTicks(4270));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 10, 11, 16, 23, 28, 462, DateTimeKind.Local).AddTicks(8357));

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Anguilla", new DateTime(2025, 10, 11, 10, 33, 22, 188, DateTimeKind.Local).AddTicks(4975), "Harris Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Moldova", new DateTime(2025, 10, 11, 18, 1, 20, 281, DateTimeKind.Local).AddTicks(1555), "Wunsch LLC" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Uruguay", new DateTime(2025, 10, 11, 13, 16, 46, 938, DateTimeKind.Local).AddTicks(7983), "Schmitt, Abshire and Sanford" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Luxembourg", new DateTime(2025, 10, 11, 4, 36, 12, 173, DateTimeKind.Local).AddTicks(4692), "Kris Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Sweden", new DateTime(2025, 10, 11, 23, 38, 45, 972, DateTimeKind.Local).AddTicks(6233), "Leannon Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Bahamas", new DateTime(2025, 10, 11, 4, 44, 14, 663, DateTimeKind.Local).AddTicks(822), "Kuhic Inc" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Virgin Islands, U.S.", new DateTime(2025, 10, 11, 3, 37, 53, 167, DateTimeKind.Local).AddTicks(9633), "Adams - Emard" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Isle of Man", new DateTime(2025, 10, 11, 16, 46, 42, 580, DateTimeKind.Local).AddTicks(6364), "Kiehn - Hartmann" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Saint Vincent and the Grenadines", new DateTime(2025, 10, 11, 11, 21, 6, 931, DateTimeKind.Local).AddTicks(1722), "Huel Group" });

            migrationBuilder.UpdateData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Country", "Created", "Name" },
                values: new object[] { "Iceland", new DateTime(2025, 10, 11, 10, 33, 48, 213, DateTimeKind.Local).AddTicks(6825), "Feil, Rutherford and Schamberger" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 9, new DateTime(2025, 10, 11, 8, 25, 7, 866, DateTimeKind.Local).AddTicks(2456), "New range of formal shirts are designed keeping you in mind. With fits and styling that will make you stand apart", 3, "Practical Fresh Towels", 7990L, "8801484555473", 63 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 11, 21, 4, 56, 974, DateTimeKind.Local).AddTicks(5269), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 6, "Practical Frozen Bacon", 1758L, "8602197361012", 51 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 10, new DateTime(2025, 10, 11, 3, 19, 22, 268, DateTimeKind.Local).AddTicks(8763), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 1, "Generic Steel Chicken", 9351L, "8237941565080", 12 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 6, new DateTime(2025, 10, 11, 16, 36, 28, 765, DateTimeKind.Local).AddTicks(5945), "The automobile layout consists of a front-engine design, with transaxle-type transmissions mounted at the rear of the engine and four wheel drive", 7, "Refined Soft Mouse", 9939L, "8336161652898", 45 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 2, new DateTime(2025, 10, 11, 20, 1, 3, 132, DateTimeKind.Local).AddTicks(4614), "The Football Is Good For Training And Recreational Purposes", 10, "Sleek Rubber Bacon", 178L, "0603923535729", 84 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 4, new DateTime(2025, 10, 11, 5, 17, 41, 742, DateTimeKind.Local).AddTicks(6337), "The Apollotech B340 is an affordable wireless mouse with reliable connectivity, 12 months battery life and modern design", 4, "Licensed Steel Pizza", 8110L, "1229696341320", 73 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 11, 20, 23, 45, 894, DateTimeKind.Local).AddTicks(6609), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 8, "Fantastic Soft Keyboard", 9394L, "1706596633651", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 4, new DateTime(2025, 10, 11, 16, 24, 26, 361, DateTimeKind.Local).AddTicks(1580), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 2, "Incredible Metal Mouse", 9692L, "9430121686431", 56 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 7, new DateTime(2025, 10, 12, 0, 12, 46, 578, DateTimeKind.Local).AddTicks(198), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 8, "Tasty Steel Chicken", 1710L, "1766483598005", 29 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 11, 14, 19, 16, 128, DateTimeKind.Local).AddTicks(8739), "The Nagasaki Lander is the trademarked name of several series of Nagasaki sport bikes, that started with the 1984 ABC800J", 7, "Licensed Granite Chair", 8637L, "4722298603362", 66 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CategoryId", "Created", "Description", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 11, 7, 8, 47, 46, DateTimeKind.Local).AddTicks(9555), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", "Incredible Soft Computer", 6768L, "9732772475151", 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 11, 19, 29, 34, 652, DateTimeKind.Local).AddTicks(8454), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 10, "Unbranded Granite Sausages", 4701L, "8573436027474", 97 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 10, new DateTime(2025, 10, 11, 12, 55, 0, 577, DateTimeKind.Local).AddTicks(5453), "The automobile layout consists of a front-engine design, with transaxle-type transmissions mounted at the rear of the engine and four wheel drive", 7, "Rustic Rubber Mouse", 720L, "3710816295435", 28 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 4, new DateTime(2025, 10, 11, 18, 38, 4, 355, DateTimeKind.Local).AddTicks(5101), "Boston's most advanced compression wear technology increases muscle oxygenation, stabilizes active muscles", 7, "Sleek Rubber Shirt", 5796L, "5878720457795", 77 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CategoryId", "Created", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 3, new DateTime(2025, 10, 11, 8, 57, 51, 134, DateTimeKind.Local).AddTicks(6696), 4, "Rustic Frozen Cheese", 7613L, "2194736302694", 85 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 5, new DateTime(2025, 10, 11, 21, 32, 39, 148, DateTimeKind.Local).AddTicks(1962), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", 8, "Tasty Rubber Cheese", 2690L, "4774445955367", 70 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 11, new DateTime(2025, 10, 11, 2, 22, 27, 80, DateTimeKind.Local).AddTicks(2471), "Andy shoes are designed to keeping in mind durability as well as trends, the most stylish range of shoes & sandals", 3, "Licensed Plastic Mouse", 8485L, "4409989205134", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "Description", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { new DateTime(2025, 10, 11, 16, 8, 12, 825, DateTimeKind.Local).AddTicks(2942), "Carbonite web goalkeeper gloves are ergonomically designed to give easy fit", "Unbranded Wooden Gloves", 9720L, "4633141672124", 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 8, new DateTime(2025, 10, 11, 12, 3, 25, 615, DateTimeKind.Local).AddTicks(5963), "The beautiful range of Apple Naturalé that has an exciting mix of natural ingredients. With the Goodness of 100% Natural Ingredients", 8, "Handcrafted Rubber Cheese", 9886L, "4022643445921", 85 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CategoryId", "Created", "Description", "ManufacturerId", "Name", "PriceCents", "Sku", "Stock" },
                values: new object[] { 1, new DateTime(2025, 10, 11, 6, 59, 27, 700, DateTimeKind.Local).AddTicks(3119), "The Football Is Good For Training And Recreational Purposes", 1, "Incredible Soft Soap", 9758L, "3390380658258", 57 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 10, 11, 2, 30, 21, 438, DateTimeKind.Local).AddTicks(5408));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 10, 11, 5, 15, 55, 520, DateTimeKind.Local).AddTicks(8774));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 10, 11, 10, 11, 27, 253, DateTimeKind.Local).AddTicks(9340));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 10, 11, 10, 40, 8, 673, DateTimeKind.Local).AddTicks(2929));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 10, 11, 10, 21, 54, 173, DateTimeKind.Local).AddTicks(5378));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 10, 11, 10, 24, 54, 716, DateTimeKind.Local).AddTicks(9991));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 10, 11, 11, 23, 23, 598, DateTimeKind.Local).AddTicks(265));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 10, 11, 8, 5, 28, 1, DateTimeKind.Local).AddTicks(7627));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 10, 11, 7, 45, 13, 877, DateTimeKind.Local).AddTicks(5045));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 10, 11, 3, 39, 2, 110, DateTimeKind.Local).AddTicks(634));
        }
    }
}
