using System;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DistributionSystem.Infrastructure.Persistence.Migrations;

[DbContext(typeof(DistributionDbContext))]
[Migration("20261231000000_AddCustomerPortalAccounts")]
public partial class AddCustomerPortalAccounts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "CustomerId",
            table: "users",
            type: "bigint",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_CustomerId",
            table: "users",
            column: "CustomerId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_users_customers_CustomerId",
            table: "users",
            column: "CustomerId",
            principalTable: "customers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.Sql(
            "INSERT INTO `roles` (`Id`, `CreatedAt`, `Description`, `IsActive`, `Name`) " +
            "VALUES (4, '2026-01-01 00:00:00.000000', 'Customer portal access', 1, 'Customer');");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DELETE FROM `roles` WHERE `Id` = 4;");

        migrationBuilder.DropForeignKey(
            name: "FK_users_customers_CustomerId",
            table: "users");

        migrationBuilder.DropIndex(
            name: "IX_users_CustomerId",
            table: "users");

        migrationBuilder.DropColumn(
            name: "CustomerId",
            table: "users");
    }
}
