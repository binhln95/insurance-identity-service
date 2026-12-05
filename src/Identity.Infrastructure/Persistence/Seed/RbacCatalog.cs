namespace Identity.Infrastructure.Persistence.Seed;

/// <summary>
/// RBAC Catalog v1: the built-in permissions, system roles and role-to-permission mapping,
/// seeded through migrations (see docs: identity-rbac-catalog-readme.md).
/// </summary>
/// <remarks>
/// Ids are fixed so the seed is stable across migrations. To change the catalog, edit this file
/// and add a migration. Never reuse or change an existing id.
/// Retired permission ids (do not reuse): ...0002 tenant:manage, ...0004 user:manage,
/// ...0006 role:manage, ...0007 api_client:manage, ...0009 policy:write.
/// </remarks>
internal static class RbacCatalog
{
    public static readonly DateTime SeededAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public sealed record PermissionSeed(Guid Id, string Code, string Description);

    public sealed record RoleSeed(Guid Id, string Code, string Name, string Description, string[] Permissions);

    private static Guid P(int n) => new($"01943d00-0000-7000-8000-{n:x12}");

    private static Guid R(int n) => new($"01943d00-0000-7000-8001-{n:x12}");

    public static readonly PermissionSeed[] Permissions =
    [
        // Identity and access management
        new(P(0x03), "user:read", "View users."),
        new(P(0x0c), "user:create", "Create users."),
        new(P(0x0d), "user:update", "Update user information."),
        new(P(0x0e), "user:lock", "Lock a user account."),
        new(P(0x0f), "user:unlock", "Unlock a user account."),
        new(P(0x10), "user:deactivate", "Deactivate a user account."),
        new(P(0x05), "role:read", "View roles."),
        new(P(0x11), "role:create", "Create roles."),
        new(P(0x12), "role:update", "Update roles."),
        new(P(0x13), "role:delete", "Delete or deactivate eligible roles."),
        new(P(0x14), "role:assign", "Assign a role to a user."),
        new(P(0x15), "role:revoke", "Revoke a role from a user."),
        new(P(0x16), "permission:read", "View the permission catalog."),

        // Customer management
        new(P(0x17), "customer:read", "View customer information."),
        new(P(0x18), "customer:create", "Create a customer record."),
        new(P(0x19), "customer:update", "Update customer information."),
        new(P(0x1a), "customer:deactivate", "Deactivate a customer record."),

        // Application and underwriting
        new(P(0x1b), "application:read", "View insurance applications."),
        new(P(0x1c), "application:create", "Create an insurance application."),
        new(P(0x1d), "application:update", "Update an eligible application."),
        new(P(0x1e), "application:submit", "Submit an application for processing."),
        new(P(0x1f), "application:withdraw", "Withdraw an eligible application."),
        new(P(0x20), "underwriting:review", "Review an application for underwriting."),
        new(P(0x21), "underwriting:request_information", "Request additional information during underwriting."),
        new(P(0x22), "underwriting:approve", "Approve an application from an underwriting perspective."),
        new(P(0x23), "underwriting:reject", "Reject an application from an underwriting perspective."),

        // Policy management
        new(P(0x08), "policy:read", "View policies."),
        new(P(0x24), "policy:issue", "Issue a policy after required approvals."),
        new(P(0x25), "policy:update", "Update eligible policy information."),
        new(P(0x26), "policy:endorse", "Create or process a policy endorsement."),
        new(P(0x27), "policy:renew", "Renew a policy."),
        new(P(0x28), "policy:cancel", "Cancel a policy."),

        // Claims management
        new(P(0x0a), "claim:read", "View claims."),
        new(P(0x29), "claim:create", "Create a claim."),
        new(P(0x2a), "claim:update", "Update eligible claim information."),
        new(P(0x2b), "claim:submit", "Submit a claim for processing."),
        new(P(0x2c), "claim:review", "Review a claim."),
        new(P(0x2d), "claim:request_information", "Request additional claim information."),
        new(P(0x0b), "claim:approve", "Approve a claim, subject to business rules and approval limits."),
        new(P(0x2e), "claim:reject", "Reject a claim, subject to business rules."),
        new(P(0x2f), "claim:close", "Close a claim."),

        // Billing and payment
        new(P(0x30), "invoice:read", "View invoices."),
        new(P(0x31), "invoice:create", "Create invoices."),
        new(P(0x32), "payment:read", "View payment information."),
        new(P(0x33), "payment:record", "Record a payment."),
        new(P(0x34), "payment:reconcile", "Reconcile payment transactions."),
        new(P(0x35), "refund:read", "View refund information."),
        new(P(0x36), "refund:create", "Create a refund request."),
        new(P(0x37), "refund:approve", "Approve a refund, subject to approval limits."),

        // Audit and platform administration
        new(P(0x38), "audit:read", "View audit events."),
        new(P(0x01), "tenant:read", "View tenants."),
        new(P(0x39), "tenant:create", "Create tenants."),
        new(P(0x3a), "tenant:update", "Update tenant configuration."),
        new(P(0x3b), "tenant:deactivate", "Deactivate a tenant."),
        new(P(0x3c), "platform:configure", "Change platform-level configuration."),
    ];

    /// <summary>System roles (tenant_id NULL): shared by all tenants and read-only for tenant administrators.</summary>
    public static readonly RoleSeed[] Roles =
    [
        new(R(0x01), "CUSTOMER", "Customer",
            "External customer who manages their own applications, policies, claims and billing information.",
            [
                "customer:read", "application:create", "application:read", "application:update", "application:submit",
                "application:withdraw", "policy:read", "claim:create", "claim:read", "claim:submit", "invoice:read", "payment:read",
            ]),
        new(R(0x02), "BROKER", "Broker",
            "External broker or intermediary who works with customers and applications assigned to them.",
            [
                "customer:read", "customer:create", "customer:update", "application:create", "application:read",
                "application:update", "application:submit", "policy:read", "claim:read", "invoice:read",
            ]),
        new(R(0x03), "UNDERWRITER", "Underwriter",
            "Reviews insurance applications and assesses risk.",
            [
                "customer:read", "application:read", "underwriting:review", "underwriting:request_information",
                "underwriting:approve", "underwriting:reject", "policy:read",
            ]),
        new(R(0x04), "POLICY_OFFICER", "Policy Officer",
            "Performs policy issuance and policy servicing operations.",
            [
                "customer:read", "application:read", "policy:read", "policy:issue", "policy:update", "policy:endorse",
                "policy:renew", "policy:cancel", "invoice:read",
            ]),
        new(R(0x05), "CLAIMS_OFFICER", "Claims Officer",
            "Reviews and processes claims within assigned authority.",
            [
                "customer:read", "policy:read", "claim:read", "claim:create", "claim:update", "claim:review",
                "claim:request_information",
            ]),
        new(R(0x06), "CLAIMS_MANAGER", "Claims Manager",
            "Supervises claims processing and performs authorized claim decisions.",
            [
                "customer:read", "policy:read", "claim:read", "claim:create", "claim:update", "claim:review",
                "claim:request_information", "claim:approve", "claim:reject", "claim:close",
            ]),
        new(R(0x07), "FINANCE_OFFICER", "Finance Officer",
            "Handles invoices, payment records, reconciliation and refund requests.",
            [
                "customer:read", "policy:read", "invoice:read", "invoice:create", "payment:read", "payment:record",
                "payment:reconcile", "refund:read", "refund:create",
            ]),
        new(R(0x08), "TENANT_ADMIN", "Tenant Admin",
            "Manages users and access configuration within one tenant.",
            [
                "user:read", "user:create", "user:update", "user:lock", "user:unlock", "user:deactivate", "role:read",
                "role:assign", "role:revoke", "permission:read", "audit:read",
            ]),
        new(R(0x09), "PLATFORM_ADMIN", "Platform Admin",
            "Manages platform-level configuration and tenant administration capabilities.",
            [
                "tenant:read", "tenant:create", "tenant:update", "tenant:deactivate", "role:read", "role:create",
                "role:update", "role:delete", "permission:read", "platform:configure", "audit:read",
            ]),
        new(R(0x0a), "COMPLIANCE_OFFICER", "Compliance Officer",
            "Reads business and audit information for compliance and oversight.",
            [
                "customer:read", "application:read", "policy:read", "claim:read", "invoice:read", "payment:read",
                "refund:read", "audit:read",
            ]),
    ];

    /// <summary>Every (role id, permission id) pair, resolved from the codes above. Throws on an unknown code.</summary>
    public static IEnumerable<(Guid RoleId, Guid PermissionId)> RolePermissions()
    {
        var byCode = Permissions.ToDictionary(p => p.Code, p => p.Id);
        foreach (var role in Roles)
        {
            foreach (var code in role.Permissions)
            {
                yield return byCode.TryGetValue(code, out var permissionId)
                    ? (role.Id, permissionId)
                    : throw new InvalidOperationException($"Role {role.Code} references unknown permission '{code}'.");
            }
        }
    }
}
