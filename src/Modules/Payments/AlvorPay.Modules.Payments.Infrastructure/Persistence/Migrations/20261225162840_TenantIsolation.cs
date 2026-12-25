using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantIsolation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnableTenantIsolation("payments", "payments");
            migrationBuilder.EnableTenantIsolation("payments", "payment_attempts");
            migrationBuilder.EnableTenantIsolation("payments", "payment_transitions");
            migrationBuilder.EnableTenantIsolation("payments", "payment_reviews");
            migrationBuilder.EnableTenantIsolation("payments", "idempotency_records");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DisableTenantIsolation("payments", "idempotency_records");
            migrationBuilder.DisableTenantIsolation("payments", "payment_reviews");
            migrationBuilder.DisableTenantIsolation("payments", "payment_transitions");
            migrationBuilder.DisableTenantIsolation("payments", "payment_attempts");
            migrationBuilder.DisableTenantIsolation("payments", "payments");
        }
    }
}
