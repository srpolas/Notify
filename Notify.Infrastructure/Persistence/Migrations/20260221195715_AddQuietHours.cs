using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQuietHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "QuietHoursEnabled",
                table: "UserContacts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "QuietHoursEnd",
                table: "UserContacts",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "QuietHoursStart",
                table: "UserContacts",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuietHoursEnabled",
                table: "UserContacts");

            migrationBuilder.DropColumn(
                name: "QuietHoursEnd",
                table: "UserContacts");

            migrationBuilder.DropColumn(
                name: "QuietHoursStart",
                table: "UserContacts");
        }
    }
}
