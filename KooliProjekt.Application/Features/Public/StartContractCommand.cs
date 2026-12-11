using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Start a new contract for myself. The result value is the id of the new contract.
    public class StartContractCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public string Too { get; set; }
        public string Kirjeldus { get; set; }
    }
}
