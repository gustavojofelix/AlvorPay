using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Audit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RequestDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "correlation_id",
                schema: "audit",
                table: "audit_entries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "details",
                schema: "audit",
                table: "audit_entries",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ip_address",
                schema: "audit",
                table: "audit_entries",
                type: "character varying(45)",
                maxLength: 45,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "correlation_id",
                schema: "audit",
                table: "audit_entries");

            migrationBuilder.DropColumn(
                name: "details",
                schema: "audit",
                table: "audit_entries");

            migrationBuilder.DropColumn(
                name: "ip_address",
                schema: "audit",
                table: "audit_entries");
        }
    }
}
