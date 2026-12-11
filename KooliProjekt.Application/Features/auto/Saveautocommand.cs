using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.auto
{
    public class Saveautocommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Mark { get; set; }
        public string Mudel { get; set; }
        public string Registreerimisnumber { get; set; }
        public string VIN { get; set; }
        public int LepingId { get; set; }
        public int UserId { get; set; }
    }
}
