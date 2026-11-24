using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.ChangePassword;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    bool RevokeOtherSessions = false) : IRequest<Result>;
