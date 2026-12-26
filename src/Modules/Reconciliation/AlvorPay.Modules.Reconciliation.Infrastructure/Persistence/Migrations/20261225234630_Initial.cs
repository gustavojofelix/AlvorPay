using System;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "reconciliation");

            migrationBuilder.CreateTable(
                name: "inbox_messages",
                schema: "reconciliation",
                columns: table => new
                {
                    consumer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox_messages", x => new { x.consumer, x.message_id });
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                schema: "reconciliation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    event_version = table.Column<int>(type: "integer", nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    trace_parent = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_error = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "reconciliation_batches",
                schema: "reconciliation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    day = table.Column<DateOnly>(type: "date", nullable: false),
                    is_simulated = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_action_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    failure_reason = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    entry_count = table.Column<int>(type: "integer", nullable: false),
                    matched_count = table.Column<int>(type: "integer", nullable: false),
                    discrepancy_count = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reconciliation_batches", x => x.id);
                    table.CheckConstraint("ck_reconciliation_batches_status", "status IN ('PENDING', 'COMPLETED', 'FAILED', 'SUPERSEDED')");
                });

            migrationBuilder.CreateTable(
                name: "statement_entries",
                schema: "reconciliation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    entry_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    provider_reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    amount_minor_units = table.Column<long>(type: "bigint", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_statement_entries", x => x.id);
                    table.CheckConstraint("ck_statement_entries_kind", "kind IN ('COLLECTION', 'REFUND')");
                    table.ForeignKey(
                        name: "fk_statement_entries_reconciliation_batches",
                        column: x => x.batch_id,
                        principalSchema: "reconciliation",
                        principalTable: "reconciliation_batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reconciliation_items",
                schema: "reconciliation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    finding = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    statement_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    refund_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expected_minor_units = table.Column<long>(type: "bigint", nullable: true),
                    expected_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    expected_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    reported_minor_units = table.Column<long>(type: "bigint", nullable: true),
                    reported_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    resolved_by = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    resolution = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reconciliation_items", x => x.id);
                    table.CheckConstraint("ck_reconciliation_items_finding", "finding IN ('MATCHED', 'MISSING_AT_PROVIDER', 'UNEXPECTED', 'DUPLICATE', 'AMOUNT_MISMATCH', 'STATUS_MISMATCH', 'REFERENCE_MISMATCH')");
                    table.CheckConstraint("ck_reconciliation_items_kind", "kind IN ('COLLECTION', 'REFUND')");
                    table.ForeignKey(
                        name: "fk_reconciliation_items_reconciliation_batches",
                        column: x => x.batch_id,
                        principalSchema: "reconciliation",
                        principalTable: "reconciliation_batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_reconciliation_items_statement_entries",
                        column: x => x.statement_entry_id,
                        principalSchema: "reconciliation",
                        principalTable: "statement_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_pending",
                schema: "reconciliation",
                table: "outbox_messages",
                column: "occurred_at",
                filter: "published_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_batches_next_action_at",
                schema: "reconciliation",
                table: "reconciliation_batches",
                column: "next_action_at",
                filter: "next_action_at IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_batches_provider_code_day",
                schema: "reconciliation",
                table: "reconciliation_batches",
                columns: new[] { "provider_code", "day" });

            migrationBuilder.CreateIndex(
                name: "ux_reconciliation_batches_pending",
                schema: "reconciliation",
                table: "reconciliation_batches",
                columns: new[] { "provider_code", "day" },
                unique: true,
                filter: "status = 'PENDING'");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_items_batch_id_id",
                schema: "reconciliation",
                table: "reconciliation_items",
                columns: new[] { "batch_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_items_open",
                schema: "reconciliation",
                table: "reconciliation_items",
                column: "id",
                filter: "finding <> 'MATCHED' AND resolved_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_items_payment_id",
                schema: "reconciliation",
                table: "reconciliation_items",
                column: "payment_id");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_items_statement_entry_id",
                schema: "reconciliation",
                table: "reconciliation_items",
                column: "statement_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_statement_entries_batch_id",
                schema: "reconciliation",
                table: "statement_entries",
                column: "batch_id");

            migrationBuilder.EnableTenantIsolation("reconciliation", "reconciliation_items");
            migrationBuilder.Sql(
                """
                CREATE FUNCTION reconciliation.refuse_change() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    RAISE EXCEPTION '% on % is not allowed', TG_OP, TG_TABLE_NAME;
                END;
                $$;

                CREATE TRIGGER statement_entries_append_only
                    BEFORE UPDATE OR DELETE OR TRUNCATE ON reconciliation.statement_entries
                    FOR EACH STATEMENT EXECUTE FUNCTION reconciliation.refuse_change();
                CREATE TRIGGER reconciliation_batches_keep
                    BEFORE DELETE OR TRUNCATE ON reconciliation.reconciliation_batches
                    FOR EACH STATEMENT EXECUTE FUNCTION reconciliation.refuse_change();
                CREATE TRIGGER reconciliation_items_keep
                    BEFORE DELETE OR TRUNCATE ON reconciliation.reconciliation_items
                    FOR EACH STATEMENT EXECUTE FUNCTION reconciliation.refuse_change();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inbox_messages",
                schema: "reconciliation");

            migrationBuilder.DropTable(
                name: "outbox_messages",
                schema: "reconciliation");

            migrationBuilder.DropTable(
                name: "reconciliation_items",
                schema: "reconciliation");

            migrationBuilder.DropTable(
                name: "statement_entries",
                schema: "reconciliation");

            migrationBuilder.DropTable(
                name: "reconciliation_batches",
                schema: "reconciliation");

            migrationBuilder.Sql("DROP FUNCTION reconciliation.refuse_change();");
        }
    }
}
