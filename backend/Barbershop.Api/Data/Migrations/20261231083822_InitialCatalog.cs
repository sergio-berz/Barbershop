using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Barbershop.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Barbers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barbers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Category = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    PriceMinCents = table.Column<int>(type: "integer", nullable: false),
                    PriceMaxCents = table.Column<int>(type: "integer", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.CheckConstraint("CK_Services_Category", "\"Category\" IN ('Main', 'Extra')");
                    table.CheckConstraint("CK_Services_Duration", "\"DurationMinutes\" > 0");
                    table.CheckConstraint("CK_Services_Prices", "\"PriceMinCents\" >= 0 AND \"PriceMaxCents\" >= \"PriceMinCents\"");
                });

            migrationBuilder.InsertData(
                table: "Barbers",
                columns: new[] { "Id", "Name", "Role" },
                values: new object[,]
                {
                    { "b1", "Alex", "Master Barber" },
                    { "b2", "Nick", "Senior Stylist" },
                    { "b3", "John", "Beard Specialist" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Category", "DurationMinutes", "Name", "PriceMaxCents", "PriceMinCents" },
                values: new object[,]
                {
                    { "e1", "Extra", 20, "Grey Hair Coverage - Hair", 1000, 500 },
                    { "e2", "Extra", 15, "Grey Hair Coverage - Beard", 700, 700 },
                    { "e3", "Extra", 10, "Threading Hair Removal", 500, 200 },
                    { "e4", "Extra", 15, "Scalp Revitalizing Treatment", 700, 700 },
                    { "e5", "Extra", 5, "Extra Wash", 200, 200 },
                    { "m1", "Main", 30, "Haircut", 1400, 1400 },
                    { "m2", "Main", 45, "Haircut & Beard Trim", 1600, 1600 },
                    { "m3", "Main", 45, "Haircut & Beard Care", 1600, 1600 },
                    { "m4", "Main", 50, "Haircut & Beard Care (Straight Razor)", 2000, 2000 },
                    { "m5", "Main", 15, "Beard Trim (Single Guard)", 400, 400 },
                    { "m6", "Main", 20, "Beard Care", 700, 700 },
                    { "m7", "Main", 30, "Beard Care (Straight Razor)", 1000, 1000 },
                    { "m8", "Main", 35, "Traditional Straight Razor Shave", 1400, 1400 },
                    { "m9", "Main", 30, "Kids Haircut (Up to 12 y/o)", 1200, 1200 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Barbers");

            migrationBuilder.DropTable(
                name: "Services");
        }
    }
}
