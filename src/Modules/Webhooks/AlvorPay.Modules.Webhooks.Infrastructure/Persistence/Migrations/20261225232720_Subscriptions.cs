using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Subscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "events",
                schema: "webhooks",
                table: "webhook_endpoints",
                type: "text[]",
                nullable: false,
                defaultValue: new[] { "payment.succeeded", "payment.failed", "payment.expired", "payment.cancelled" });

            // Existing webhooks keep what they receive today. New rows always name their events.
            migrationBuilder.Sql("ALTER TABLE webhooks.webhook_endpoints ALTER COLUMN events DROP DEFAULT;");

            migrationBuilder.AddColumn<Guid>(
                name: "payment_id",
                schema: "webhooks",
                table: "webhook_deliveries",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "refund_id",
                schema: "webhooks",
                table: "webhook_deliveries",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE webhooks.webhook_deliveries SET payment_id = (payload::jsonb -> 'data' ->> 'paymentId')::uuid;
                ALTER TABLE webhooks.webhook_deliveries ALTER COLUMN payment_id DROP DEFAULT;
                """);

            migrationBuilder.CreateIndex(
                name: "ix_webhook_endpoints_merchant_id",
                schema: "webhooks",
                table: "webhook_endpoints",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_webhook_deliveries_merchant_id_id",
                schema: "webhooks",
                table: "webhook_deliveries",
                columns: new[] { "merchant_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_webhook_deliveries_payment_id",
                schema: "webhooks",
                table: "webhook_deliveries",
                column: "payment_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_webhook_endpoints_merchant_id",
                schema: "webhooks",
                table: "webhook_endpoints");

            migrationBuilder.DropIndex(
                name: "ix_webhook_deliveries_merchant_id_id",
                schema: "webhooks",
                table: "webhook_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_webhook_deliveries_payment_id",
                schema: "webhooks",
                table: "webhook_deliveries");

            migrationBuilder.DropColumn(
                name: "events",
                schema: "webhooks",
                table: "webhook_endpoints");

            migrationBuilder.DropColumn(
                name: "payment_id",
                schema: "webhooks",
                table: "webhook_deliveries");

            migrationBuilder.DropColumn(
                name: "refund_id",
                schema: "webhooks",
                table: "webhook_deliveries");
        }
    }
}
