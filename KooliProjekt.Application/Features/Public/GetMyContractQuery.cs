using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Show one of my contracts together with its cars
    public class GetMyContractQuery : IRequest<OperationResult<LepingListDto>>
    {
        public int Id { get; set; }
    }
}
