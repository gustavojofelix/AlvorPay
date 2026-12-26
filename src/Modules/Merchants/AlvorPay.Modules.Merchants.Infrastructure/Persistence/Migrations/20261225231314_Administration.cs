using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Administration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "address",
                schema: "merchants",
                table: "merchants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_email",
                schema: "merchants",
                table: "merchants",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_name",
                schema: "merchants",
                table: "merchants",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_phone",
                schema: "merchants",
                table: "merchants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "daily_amount",
                schema: "merchants",
                table: "merchants",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "legal_name",
                schema: "merchants",
                table: "merchants",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "max_amount",
                schema: "merchants",
                table: "merchants",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "min_amount",
                schema: "merchants",
                table: "merchants",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tax_number",
                schema: "merchants",
                table: "merchants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "verification",
                schema: "merchants",
                table: "merchants",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "NOT_SUBMITTED");

            migrationBuilder.AddColumn<string>(
                name: "verification_note",
                schema: "merchants",
                table: "merchants",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "website",
                schema: "merchants",
                table: "merchants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                schema: "merchants",
                table: "applications",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "disabled_at",
                schema: "merchants",
                table: "applications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string[]>(
                name: "payment_methods",
                schema: "merchants",
                table: "applications",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "last_used_at",
                schema: "merchants",
                table: "api_credentials",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string[]>(
                name: "scopes",
                schema: "merchants",
                table: "api_credentials",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            // Keys that exist already could do everything, so they keep all scopes.
            migrationBuilder.Sql(
                """
                UPDATE merchants.api_credentials SET scopes = ARRAY[
                    'payments:read', 'payments:write', 'refunds:read', 'refunds:write', 'checkout:write'];
                """);

            migrationBuilder.AddCheckConstraint(
                name: "ck_merchants_limits",
                schema: "merchants",
                table: "merchants",
                sql: "min_amount > 0 AND max_amount > 0 AND daily_amount > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_merchants_verification",
                schema: "merchants",
                table: "merchants",
                sql: "verification IN ('NOT_SUBMITTED', 'SUBMITTED', 'VERIFIED', 'REJECTED')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_applications_payment_methods",
                schema: "merchants",
                table: "applications",
                sql: "payment_methods <@ ARRAY['MPESA', 'EMOLA', 'VISA', 'MASTERCARD']::text[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_merchants_limits",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropCheckConstraint(
                name: "ck_merchants_verification",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropCheckConstraint(
                name: "ck_applications_payment_methods",
                schema: "merchants",
                table: "applications");

            migrationBuilder.DropColumn(
                name: "address",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "contact_email",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "contact_name",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "contact_phone",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "daily_amount",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "legal_name",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "max_amount",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "min_amount",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "tax_number",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "verification",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "verification_note",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "website",
                schema: "merchants",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "description",
                schema: "merchants",
                table: "applications");

            migrationBuilder.DropColumn(
                name: "disabled_at",
                schema: "merchants",
                table: "applications");

            migrationBuilder.DropColumn(
                name: "payment_methods",
                schema: "merchants",
                table: "applications");

            migrationBuilder.DropColumn(
                name: "last_used_at",
                schema: "merchants",
                table: "api_credentials");

            migrationBuilder.DropColumn(
                name: "scopes",
                schema: "merchants",
                table: "api_credentials");
        }
    }
}
