using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Leping
{
    public class SaveLepingCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Too { get; set; }
        public string Kirjeldus { get; set; }
        public decimal Makse { get; set; }
        public decimal Grandtotal { get; set; }
        public int UserId { get; set; }
    }
}
