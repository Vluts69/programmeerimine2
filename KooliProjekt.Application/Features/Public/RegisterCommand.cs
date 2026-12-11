using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Register as a new user
    public class RegisterCommand : IRequest<OperationResult>, ITransactional
    {
        public string Nimi { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
