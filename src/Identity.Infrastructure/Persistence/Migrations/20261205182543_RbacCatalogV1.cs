using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RbacCatalogV1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_roles_tenant_id_name",
                schema: "identity",
                table: "roles");

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000002"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000004"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000006"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000007"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000009"));

            migrationBuilder.AddColumn<string>(
                name: "code",
                schema: "identity",
                table: "roles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            // Roles created before codes existed: derive the code from the (lower-case) name,
            // e.g. "claims handler" -> "CLAIMS_HANDLER", so the unique index below can be created.
            migrationBuilder.Sql("""
                UPDATE identity.roles
                SET code = left(upper(trim(both '_' from regexp_replace(name, '[^a-zA-Z0-9]+', '_', 'g'))), 50)
                WHERE code = '';
                """);

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000001"),
                column: "description",
                value: "View tenants.");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000003"),
                column: "description",
                value: "View users.");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000005"),
                column: "description",
                value: "View roles.");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000008"),
                column: "description",
                value: "View policies.");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000a"),
                column: "description",
                value: "View claims.");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000b"),
                column: "description",
                value: "Approve a claim, subject to business rules and approval limits.");

            migrationBuilder.InsertData(
                schema: "identity",
                table: "permissions",
                columns: new[] { "id", "code", "created_at", "description", "updated_at", "version" },
                values: new object[,]
                {
                    { new Guid("01943d00-0000-7000-8000-00000000000c"), "user:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create users.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000000d"), "user:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update user information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000000e"), "user:lock", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lock a user account.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000000f"), "user:unlock", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Unlock a user account.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000010"), "user:deactivate", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Deactivate a user account.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000011"), "role:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create roles.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000012"), "role:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update roles.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000013"), "role:delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Delete or deactivate eligible roles.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000014"), "role:assign", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Assign a role to a user.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000015"), "role:revoke", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Revoke a role from a user.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000016"), "permission:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View the permission catalog.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), "customer:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View customer information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000018"), "customer:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create a customer record.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000019"), "customer:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update customer information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001a"), "customer:deactivate", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Deactivate a customer record.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), "application:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View insurance applications.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001c"), "application:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create an insurance application.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001d"), "application:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update an eligible application.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001e"), "application:submit", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Submit an application for processing.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000001f"), "application:withdraw", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Withdraw an eligible application.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000020"), "underwriting:review", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Review an application for underwriting.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000021"), "underwriting:request_information", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Request additional information during underwriting.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000022"), "underwriting:approve", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Approve an application from an underwriting perspective.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000023"), "underwriting:reject", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reject an application from an underwriting perspective.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000024"), "policy:issue", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Issue a policy after required approvals.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000025"), "policy:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update eligible policy information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000026"), "policy:endorse", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create or process a policy endorsement.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000027"), "policy:renew", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Renew a policy.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000028"), "policy:cancel", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cancel a policy.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000029"), "claim:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create a claim.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002a"), "claim:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update eligible claim information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002b"), "claim:submit", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Submit a claim for processing.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002c"), "claim:review", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Review a claim.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002d"), "claim:request_information", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Request additional claim information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002e"), "claim:reject", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reject a claim, subject to business rules.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000002f"), "claim:close", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Close a claim.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), "invoice:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View invoices.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000031"), "invoice:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create invoices.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000032"), "payment:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View payment information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000033"), "payment:record", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Record a payment.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000034"), "payment:reconcile", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reconcile payment transactions.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000035"), "refund:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View refund information.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000036"), "refund:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create a refund request.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000037"), "refund:approve", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Approve a refund, subject to approval limits.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000038"), "audit:read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View audit events.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000039"), "tenant:create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create tenants.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000003a"), "tenant:update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Update tenant configuration.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000003b"), "tenant:deactivate", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Deactivate a tenant.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-00000000003c"), "platform:configure", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Change platform-level configuration.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "roles",
                columns: new[] { "id", "code", "created_at", "description", "is_system", "name", "tenant_id", "updated_at", "version" },
                values: new object[,]
                {
                    { new Guid("01943d00-0000-7000-8001-000000000001"), "CUSTOMER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "External customer who manages their own applications, policies, claims and billing information.", true, "Customer", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000002"), "BROKER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "External broker or intermediary who works with customers and applications assigned to them.", true, "Broker", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000003"), "UNDERWRITER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reviews insurance applications and assesses risk.", true, "Underwriter", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000004"), "POLICY_OFFICER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Performs policy issuance and policy servicing operations.", true, "Policy Officer", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000005"), "CLAIMS_OFFICER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reviews and processes claims within assigned authority.", true, "Claims Officer", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000006"), "CLAIMS_MANAGER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Supervises claims processing and performs authorized claim decisions.", true, "Claims Manager", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000007"), "FINANCE_OFFICER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Handles invoices, payment records, reconciliation and refund requests.", true, "Finance Officer", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000008"), "TENANT_ADMIN", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Manages users and access configuration within one tenant.", true, "Tenant Admin", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-000000000009"), "PLATFORM_ADMIN", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Manages platform-level configuration and tenant administration capabilities.", true, "Platform Admin", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8001-00000000000a"), "COMPLIANCE_OFFICER", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reads business and audit information for compliance and oversight.", true, "Compliance Officer", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[,]
                {
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000001c"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000001d"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000001e"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000001f"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-00000000002b"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-000000000001") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-000000000018"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-000000000019"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-00000000001c"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-00000000001d"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-00000000001e"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000002") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000020"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000021"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000022"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000023"), new Guid("01943d00-0000-7000-8001-000000000003") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000024"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000025"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000026"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000027"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000028"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000004") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-00000000002a"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-00000000002c"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-00000000002d"), new Guid("01943d00-0000-7000-8001-000000000005") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000000b"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000002a"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000002c"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000002d"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000002e"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-00000000002f"), new Guid("01943d00-0000-7000-8001-000000000006") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000031"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000033"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000034"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000035"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000036"), new Guid("01943d00-0000-7000-8001-000000000007") },
                    { new Guid("01943d00-0000-7000-8000-000000000003"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000005"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-00000000000c"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-00000000000d"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-00000000000e"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-00000000000f"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000010"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000014"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000015"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000016"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-000000000008") },
                    { new Guid("01943d00-0000-7000-8000-000000000001"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000005"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000011"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000012"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000013"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000016"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000039"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-00000000003a"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-00000000003b"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-00000000003c"), new Guid("01943d00-0000-7000-8001-000000000009") },
                    { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-000000000035"), new Guid("01943d00-0000-7000-8001-00000000000a") },
                    { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-00000000000a") }
                });

            migrationBuilder.CreateIndex(
                name: "ix_roles_tenant_id_code",
                schema: "identity",
                table: "roles",
                columns: new[] { "tenant_id", "code" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_roles_tenant_id_code",
                schema: "identity",
                table: "roles");

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000037"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001c"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001d"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001e"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001f"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002b"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-000000000001") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000018"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000019"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001c"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001d"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001e"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000002") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000020"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000021"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000022"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000023"), new Guid("01943d00-0000-7000-8001-000000000003") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000024"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000025"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000026"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000027"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000028"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000004") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002a"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002c"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002d"), new Guid("01943d00-0000-7000-8001-000000000005") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000b"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000029"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002a"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002c"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002d"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002e"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000002f"), new Guid("01943d00-0000-7000-8001-000000000006") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000031"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000033"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000034"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000035"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000036"), new Guid("01943d00-0000-7000-8001-000000000007") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000003"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000005"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000c"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000d"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000e"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000f"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000010"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000014"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000015"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000016"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-000000000008") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000001"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000005"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000011"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000012"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000013"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000016"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000039"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000003a"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000003b"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000003c"), new Guid("01943d00-0000-7000-8001-000000000009") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000008"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000000a"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000017"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-00000000001b"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000030"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000032"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000035"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01943d00-0000-7000-8000-000000000038"), new Guid("01943d00-0000-7000-8001-00000000000a") });

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000010"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000011"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000012"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000013"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000014"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000015"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000016"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000017"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000018"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000019"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000001f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000020"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000021"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000022"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000023"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000024"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000025"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000026"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000027"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000028"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000029"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000002f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000030"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000031"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000032"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000033"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000034"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000035"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000036"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000038"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000039"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000003a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000003b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000003c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000001"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000002"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000003"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000004"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000005"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000006"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000007"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000008"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-000000000009"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8001-00000000000a"));

            migrationBuilder.DropColumn(
                name: "code",
                schema: "identity",
                table: "roles");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000001"),
                column: "description",
                value: "View tenants");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000003"),
                column: "description",
                value: "View users");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000005"),
                column: "description",
                value: "View roles and their permissions");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-000000000008"),
                column: "description",
                value: "View insurance policies");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000a"),
                column: "description",
                value: "View claims");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "permissions",
                keyColumn: "id",
                keyValue: new Guid("01943d00-0000-7000-8000-00000000000b"),
                column: "description",
                value: "Approve or reject claims");

            migrationBuilder.InsertData(
                schema: "identity",
                table: "permissions",
                columns: new[] { "id", "code", "created_at", "description", "updated_at", "version" },
                values: new object[,]
                {
                    { new Guid("01943d00-0000-7000-8000-000000000002"), "tenant:manage", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create, update and suspend tenants", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000004"), "user:manage", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create, update, lock and delete users", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000006"), "role:manage", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create roles, change permissions, assign roles", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000007"), "api_client:manage", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Register and rotate API clients", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L },
                    { new Guid("01943d00-0000-7000-8000-000000000009"), "policy:write", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Create and change insurance policies", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L }
                });

            migrationBuilder.CreateIndex(
                name: "ix_roles_tenant_id_name",
                schema: "identity",
                table: "roles",
                columns: new[] { "tenant_id", "name" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }
    }
}
