using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Remove one of my cars from its contract
    public class RemoveCarFromMyContractCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
