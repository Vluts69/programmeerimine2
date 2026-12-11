using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Change my own name
    public class UpdateMyProfileCommand : IRequest<OperationResult>, ITransactional
    {
        public string Nimi { get; set; }
    }
}
