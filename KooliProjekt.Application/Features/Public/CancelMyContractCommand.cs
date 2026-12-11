using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Cancel (delete) my contract. Not possible after something has been paid.
    public class CancelMyContractCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
