using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TruckFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixEntityRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_LoadId_DriverId",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "AgreedCurrency",
                table: "Trips",
                newName: "Currency");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Offers",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Loads",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateTable(
                name: "VehicleTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleTypes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "VehicleTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Truck" },
                    { 2, "Trailer" },
                    { 3, "Pickup" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_OfferId",
                table: "Trips",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_DriverId",
                table: "Offers",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_LoadId_DriverId",
                table: "Offers",
                columns: new[] { "LoadId", "DriverId" },
                unique: true,
                filter: "[Status] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_VehicleId",
                table: "Offers",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_DriverProfiles_DriverId",
                table: "Offers",
                column: "DriverId",
                principalTable: "DriverProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Loads_LoadId",
                table: "Offers",
                column: "LoadId",
                principalTable: "Loads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Vehicles_VehicleId",
                table: "Offers",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_DriverProfiles_DriverId",
                table: "Vehicles",
                column: "DriverId",
                principalTable: "DriverProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_DriverProfiles_DriverId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Loads_LoadId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Vehicles_VehicleId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_DriverProfiles_DriverId",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "VehicleTypes");

            migrationBuilder.DropIndex(
                name: "IX_Trips_OfferId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Offers_DriverId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_LoadId_DriverId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_VehicleId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Loads");

            migrationBuilder.RenameColumn(
                name: "Currency",
                table: "Trips",
                newName: "AgreedCurrency");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_LoadId_DriverId",
                table: "Offers",
                columns: new[] { "LoadId", "DriverId" });
        }
    }
}
