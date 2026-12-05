using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Common.Options;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Microsoft.Extensions.Options;

namespace Identity.Application.Features.Auth.Register;

public sealed class RegisterCommandHandler(
    AccountLookup lookup,
    IUserRepository users,
    IPasswordHasher passwordHasher,
    OneTimeTokenService oneTimeTokens,
    IEmailSender emailSender,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<AuthOptions> options)
    : ICommandHandler<RegisterCommand, RegisterResult>
{
    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var tenant = await lookup.FindActiveTenantAsync(request.TenantCode, cancellationToken)
            ?? throw AuthException.TenantNotFound();

        if (!tenant.Settings.AllowSelfRegistration)
        {
            throw AuthException.SelfRegistrationDisabled();
        }

        var email = Email.Create(request.Email);
        if (await users.EmailExistsAsync(tenant.Id, email, cancellationToken))
        {
            throw AuthException.EmailAlreadyRegistered();
        }

        tenant.Settings.EnsurePasswordAllowed(request.Password);

        var user = User.Register(tenant, email, request.DisplayName, UserType.Customer, passwordHasher.Hash(request.Password), clock.UtcNow);
        users.Add(user);

        var token = await oneTimeTokens.IssueAsync(user.Id, VerificationPurpose.EmailVerification, options.Value.EmailVerificationLifetime, cancellationToken);
        auditLog.Record(AuditEventTypes.UserRegistered, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Sent after commit: never email a token that was not saved.
        await emailSender.SendEmailVerificationAsync(email.Value, token, cancellationToken);

        return new RegisterResult(user.Id.Value, EmailVerificationRequired: true);
    }
}
