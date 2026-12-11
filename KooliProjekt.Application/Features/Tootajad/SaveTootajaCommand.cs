using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tootajad
{
    public class SaveTootajaCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public string Nimi { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Roll { get; set; }
        public bool IsAdmin { get; set; }
    }
}
