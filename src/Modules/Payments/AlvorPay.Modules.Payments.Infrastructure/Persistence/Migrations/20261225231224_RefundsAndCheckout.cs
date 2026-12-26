using System;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RefundsAndCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_payment_reviews_reason",
                schema: "payments",
                table: "payment_reviews");

            migrationBuilder.DropCheckConstraint(
                name: "ck_payment_attempts_outcome",
                schema: "payments",
                table: "payment_attempts");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "cancel_requested_at",
                schema: "payments",
                table: "payments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "cancel_sent_at",
                schema: "payments",
                table: "payments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cancel_url",
                schema: "payments",
                table: "payments",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "checkout_session_id",
                schema: "payments",
                table: "payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "customer_email",
                schema: "payments",
                table: "payments",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "customer_name",
                schema: "payments",
                table: "payments",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                schema: "payments",
                table: "payments",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "metadata",
                schema: "payments",
                table: "payments",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "refunded_minor_units",
                schema: "payments",
                table: "payments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "reserved_refund_minor_units",
                schema: "payments",
                table: "payments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "return_url",
                schema: "payments",
                table: "payments",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "settlement_status",
                schema: "payments",
                table: "payments",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "NOT_DUE");

            migrationBuilder.Sql(
                "UPDATE payments.payments SET settlement_status = 'AWAITING' WHERE status = 'SUCCEEDED';");

            migrationBuilder.CreateTable(
                name: "checkout_sessions",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    amount_minor_units = table.Column<long>(type: "bigint", nullable: false),
                    currency = table.Column<string>(type: "character(3)", nullable: false),
                    methods = table.Column<string[]>(type: "text[]", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    cancel_url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    customer_email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    customer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    return_url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_checkout_sessions", x => x.id);
                    table.CheckConstraint("ck_checkout_sessions_amount", "amount_minor_units > 0");
                    table.CheckConstraint("ck_checkout_sessions_currency", "currency ~ '^[A-Z]{3}$'");
                });

            migrationBuilder.CreateTable(
                name: "provider_callbacks",
                schema: "payments",
                columns: table => new
                {
                    provider_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    event_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_provider_callbacks", x => new { x.provider_code, x.event_id });
                    table.CheckConstraint("ck_provider_callbacks_outcome", "outcome IN ('UNKNOWN', 'ACCEPTED', 'CUSTOMER_ACTION_NEEDED', 'SUCCEEDED', 'FAILED', 'EXPIRED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "fk_provider_callbacks_payments",
                        column: x => x.payment_id,
                        principalSchema: "payments",
                        principalTable: "payments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refunds",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    application_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount_minor_units = table.Column<long>(type: "bigint", nullable: false),
                    currency = table.Column<string>(type: "character(3)", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    provider_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    reference = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    provider_reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    failure_reason = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    next_action_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    check_count = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refunds", x => x.id);
                    table.CheckConstraint("ck_refunds_amount", "amount_minor_units > 0");
                    table.CheckConstraint("ck_refunds_currency", "currency ~ '^[A-Z]{3}$'");
                    table.CheckConstraint("ck_refunds_status", "status IN ('PENDING', 'PROCESSING', 'SUCCEEDED', 'FAILED')");
                    table.ForeignKey(
                        name: "fk_refunds_payments",
                        column: x => x.payment_id,
                        principalSchema: "payments",
                        principalTable: "payments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refund_transitions",
                schema: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    refund_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    to_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    reason = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    trace_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refund_transitions", x => x.id);
                    table.ForeignKey(
                        name: "fk_refund_transitions_refunds",
                        column: x => x.refund_id,
                        principalSchema: "payments",
                        principalTable: "refunds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_payments_merchant_id_created_at",
                schema: "payments",
                table: "payments",
                columns: new[] { "merchant_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ux_payments_checkout_session_open",
                schema: "payments",
                table: "payments",
                column: "checkout_session_id",
                unique: true,
                filter: "checkout_session_id IS NOT NULL AND status IN ('CREATED', 'PENDING', 'PROCESSING', 'SUCCEEDED')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payments_refunds",
                schema: "payments",
                table: "payments",
                sql: "refunded_minor_units >= 0 AND refunded_minor_units <= reserved_refund_minor_units AND reserved_refund_minor_units <= amount_minor_units");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payments_settlement",
                schema: "payments",
                table: "payments",
                sql: "settlement_status IN ('NOT_DUE', 'AWAITING', 'SETTLED')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payment_reviews_reason",
                schema: "payments",
                table: "payment_reviews",
                sql: "reason IN ('OUTCOME_UNKNOWN', 'AMOUNT_MISMATCH', 'REFERENCE_MISMATCH', 'CONTRADICTS_FINAL_STATUS', 'REFUND_OUTCOME_UNKNOWN', 'REFUND_AMOUNT_MISMATCH')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payment_attempts_outcome",
                schema: "payments",
                table: "payment_attempts",
                sql: "outcome IN ('UNKNOWN', 'ACCEPTED', 'CUSTOMER_ACTION_NEEDED', 'SUCCEEDED', 'FAILED', 'EXPIRED', 'CANCELLED')");

            migrationBuilder.CreateIndex(
                name: "ix_checkout_sessions_application_id_created_at",
                schema: "payments",
                table: "checkout_sessions",
                columns: new[] { "application_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_provider_callbacks_payment_id",
                schema: "payments",
                table: "provider_callbacks",
                column: "payment_id");

            migrationBuilder.CreateIndex(
                name: "ix_refund_transitions_refund_id",
                schema: "payments",
                table: "refund_transitions",
                column: "refund_id");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_merchant_id_id",
                schema: "payments",
                table: "refunds",
                columns: new[] { "merchant_id", "id" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_refunds_next_action_at",
                schema: "payments",
                table: "refunds",
                column: "next_action_at",
                filter: "next_action_at IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_payment_id",
                schema: "payments",
                table: "refunds",
                column: "payment_id");

            migrationBuilder.CreateIndex(
                name: "ux_refunds_reference",
                schema: "payments",
                table: "refunds",
                column: "reference",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_payments_checkout_sessions",
                schema: "payments",
                table: "payments",
                column: "checkout_session_id",
                principalSchema: "payments",
                principalTable: "checkout_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.EnableTenantIsolation("payments", "refunds");
            migrationBuilder.EnableTenantIsolation("payments", "refund_transitions");
            migrationBuilder.EnableTenantIsolation("payments", "checkout_sessions");
            migrationBuilder.Sql(
                """
                CREATE TRIGGER refund_transitions_append_only
                    BEFORE UPDATE OR DELETE OR TRUNCATE ON payments.refund_transitions
                    FOR EACH STATEMENT EXECUTE FUNCTION payments.refuse_change();
                CREATE TRIGGER refunds_keep
                    BEFORE DELETE OR TRUNCATE ON payments.refunds
                    FOR EACH STATEMENT EXECUTE FUNCTION payments.refuse_change();
                CREATE TRIGGER provider_callbacks_append_only
                    BEFORE UPDATE OR DELETE OR TRUNCATE ON payments.provider_callbacks
                    FOR EACH STATEMENT EXECUTE FUNCTION payments.refuse_change();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payments_checkout_sessions",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropTable(
                name: "checkout_sessions",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "provider_callbacks",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "refund_transitions",
                schema: "payments");

            migrationBuilder.DropTable(
                name: "refunds",
                schema: "payments");

            migrationBuilder.DropIndex(
                name: "ix_payments_merchant_id_created_at",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropIndex(
                name: "ux_payments_checkout_session_open",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropCheckConstraint(
                name: "ck_payments_refunds",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropCheckConstraint(
                name: "ck_payments_settlement",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropCheckConstraint(
                name: "ck_payment_reviews_reason",
                schema: "payments",
                table: "payment_reviews");

            migrationBuilder.DropCheckConstraint(
                name: "ck_payment_attempts_outcome",
                schema: "payments",
                table: "payment_attempts");

            migrationBuilder.DropColumn(
                name: "cancel_requested_at",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "cancel_sent_at",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "cancel_url",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "checkout_session_id",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "customer_email",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "customer_name",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "description",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "metadata",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "refunded_minor_units",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "reserved_refund_minor_units",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "return_url",
                schema: "payments",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "settlement_status",
                schema: "payments",
                table: "payments");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payment_reviews_reason",
                schema: "payments",
                table: "payment_reviews",
                sql: "reason IN ('OUTCOME_UNKNOWN', 'AMOUNT_MISMATCH', 'REFERENCE_MISMATCH', 'CONTRADICTS_FINAL_STATUS')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_payment_attempts_outcome",
                schema: "payments",
                table: "payment_attempts",
                sql: "outcome IN ('UNKNOWN', 'ACCEPTED', 'CUSTOMER_ACTION_NEEDED', 'SUCCEEDED', 'FAILED', 'EXPIRED')");
        }
    }
}
