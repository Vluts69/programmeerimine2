using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Features.Leping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Leping
{
    public class DeleteLepingCommandHandler : IRequestHandler<DeleteLepingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteLepingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteLepingCommand request, CancellationToken cancellationToken)
        {
            await _dbContext.Autod
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync();

            await _dbContext.Lepingud
                .Where(leping => leping.Id == request.Id)
                .ExecuteDeleteAsync();

            return new OperationResult();
        }
    }
}

