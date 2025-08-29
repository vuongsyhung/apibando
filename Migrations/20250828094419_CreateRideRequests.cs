using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class CreateRideRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RideRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CustomerPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PickupLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    DropoffLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    VehicleType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SeatCount = table.Column<int>(type: "integer", nullable: false),
                    RequesterName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RequesterPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FareAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PayerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PaymentMethod = table.Column<int>(type: "integer", nullable: false),
                    PayerPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RideRequests", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RideRequests_CustomerPhone",
                table: "RideRequests",
                column: "CustomerPhone");

            migrationBuilder.CreateIndex(
                name: "IX_RideRequests_PayerPhone",
                table: "RideRequests",
                column: "PayerPhone");

            migrationBuilder.CreateIndex(
                name: "IX_RideRequests_RequesterPhone",
                table: "RideRequests",
                column: "RequesterPhone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RideRequests");
        }
    }
}
