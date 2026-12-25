using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MerchantPaymentMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "payment_methods",
                schema: "merchants",
                table: "merchants",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            migrationBuilder.AddCheckConstraint(
                name: "ck_merchants_payment_methods",
                schema: "merchants",
                table: "merchants",
                sql: "payment_methods <@ ARRAY['MPESA', 'EMOLA', 'VISA', 'MASTERCARD']::text[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_merchants_payment_methods",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "payment_methods",
                schema: "merchants",
                table: "merchants");
        }
    }
}
