using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantIsolation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnableTenantIsolation("webhooks", "webhook_endpoints");
            migrationBuilder.EnableTenantIsolation("webhooks", "webhook_secrets");
            migrationBuilder.EnableTenantIsolation("webhooks", "webhook_deliveries");
            migrationBuilder.EnableTenantIsolation("webhooks", "webhook_attempts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DisableTenantIsolation("webhooks", "webhook_attempts");
            migrationBuilder.DisableTenantIsolation("webhooks", "webhook_deliveries");
            migrationBuilder.DisableTenantIsolation("webhooks", "webhook_secrets");
            migrationBuilder.DisableTenantIsolation("webhooks", "webhook_endpoints");
        }
    }
}
