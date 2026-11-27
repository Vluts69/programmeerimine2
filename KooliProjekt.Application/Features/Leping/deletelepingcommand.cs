using KooliProjekt.Application.Behaviors;
using MediatR;
using System;
using KooliProjekt.Application.Infrastructure.Results;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Features.Leping
{
    public class DeleteLepingCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
