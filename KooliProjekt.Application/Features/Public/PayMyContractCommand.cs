using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Short cut: pay the whole contract
    public class PayMyContractCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
