using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Show my own profile
    public class GetMyProfileQuery : IRequest<OperationResult<TootajaDto>>
    {
    }
}
