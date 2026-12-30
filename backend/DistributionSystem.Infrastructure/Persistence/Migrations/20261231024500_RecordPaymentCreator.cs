using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DistributionSystem.Infrastructure.Persistence.Migrations;

[DbContext(typeof(DistributionDbContext))]
[Migration("20261231024500_RecordPaymentCreator")]
public partial class RecordPaymentCreator : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "CreatedByUserId",
            table: "payments",
            type: "bigint",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_payments_CreatedByUserId",
            table: "payments",
            column: "CreatedByUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_payments_users_CreatedByUserId",
            table: "payments",
            column: "CreatedByUserId",
            principalTable: "users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_payments_users_CreatedByUserId",
            table: "payments");

        migrationBuilder.DropIndex(
            name: "IX_payments_CreatedByUserId",
            table: "payments");

        migrationBuilder.DropColumn(
            name: "CreatedByUserId",
            table: "payments");
    }
}
