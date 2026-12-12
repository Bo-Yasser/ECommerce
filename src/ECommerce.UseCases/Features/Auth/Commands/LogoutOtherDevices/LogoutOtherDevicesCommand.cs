using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.Auth.Commands.LogoutOtherDevices;

public sealed record LogoutOtherDevicesCommand : IRequest<Result>;
