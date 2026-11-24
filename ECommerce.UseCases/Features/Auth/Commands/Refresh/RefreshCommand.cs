using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Auth.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Auth.Commands.Refresh;
public sealed record RefreshCommand(string Token) : IRequest<Result<AuthResponse>>;
