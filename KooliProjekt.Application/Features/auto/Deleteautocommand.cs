using KooliProjekt.Application.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Infrastructure.Results;



namespace KooliProjekt.Application.Features.auto

{
    public class Deleteautocommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
