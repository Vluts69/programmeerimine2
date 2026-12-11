using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Add a car to one of my contracts. The result value is the id of the new car.
    public class AddCarToMyContractCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int LepingId { get; set; }
        public string Mark { get; set; }
        public string Mudel { get; set; }
        public string Registreerimisnumber { get; set; }
        public string VIN { get; set; }
    }
}
