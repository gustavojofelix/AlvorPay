using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantIsolation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnableTenantIsolation("merchants", "merchants", merchantColumn: "id");
            migrationBuilder.EnableTenantIsolation("merchants", "applications");
            migrationBuilder.EnableTenantIsolation("merchants", "api_credentials");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DisableTenantIsolation("merchants", "api_credentials");
            migrationBuilder.DisableTenantIsolation("merchants", "applications");
            migrationBuilder.DisableTenantIsolation("merchants", "merchants");
        }
    }
}
