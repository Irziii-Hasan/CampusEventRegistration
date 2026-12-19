using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusEventRegistration.Migrations
{
    /// <inheritdoc />
    public partial class AddSeatsAndRegistrationDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                table: "Registrations",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<int>(
                name: "AvailableSeats",
                table: "Events",
                type: "int",
                nullable: false,
                defaultValue: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                table: "Registrations");

            migrationBuilder.DropColumn(
                name: "AvailableSeats",
                table: "Events");
        }
    }
}
