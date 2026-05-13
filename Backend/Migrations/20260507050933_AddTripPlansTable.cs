using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTripPlansTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Beehives");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "SampleRecords",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.CreateTable(
                name: "TripPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Destination = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TravelDate = table.Column<DateTime>(type: "date", nullable: false),
                    Travelers = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Budget = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Planned"),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlans", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TripPlans_Destination",
                table: "TripPlans",
                column: "Destination");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlans_Status",
                table: "TripPlans",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TripPlans");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "SampleRecords",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.CreateTable(
                name: "Beehives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ApiaryLocation = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    HiveCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    HoneyKg = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    InspectionDate = table.Column<DateTime>(type: "date", nullable: false),
                    IsHealthy = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beehives", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beehives_ApiaryLocation",
                table: "Beehives",
                column: "ApiaryLocation");

            migrationBuilder.CreateIndex(
                name: "IX_Beehives_HiveCode",
                table: "Beehives",
                column: "HiveCode");
        }
    }
}
