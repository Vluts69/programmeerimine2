using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Change my own password
    public class ChangeMyPasswordCommand : IRequest<OperationResult>, ITransactional
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
