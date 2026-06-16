using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projekt1.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePriceAfterDiscount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$12$5txBuGRfuB4vteu1yQNMwOUvpZA70dum1f1G7uXPgRGnmRr8kwRU2");

            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$12$6i4I8FMrxrrlCfwkNho4J.207NgBwUrzi2QqOvEnmqoZPcpawfJ3i");

            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$12$HK.8j/qvQ/VInLVyHJMdZuZMsnEDYjjIN5ngYG0gxPfJ4offVuTs.");

            migrationBuilder.UpdateData(
                table: "Subscription",
                keyColumn: "Id",
                keyValue: 1,
                column: "CurrentPeriodEndDate",
                value: new DateTime(2021, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "Password1");

            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "Password2");

            migrationBuilder.UpdateData(
                table: "Employee",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "Password3");

            migrationBuilder.UpdateData(
                table: "Subscription",
                keyColumn: "Id",
                keyValue: 1,
                column: "CurrentPeriodEndDate",
                value: new DateTime(1, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
