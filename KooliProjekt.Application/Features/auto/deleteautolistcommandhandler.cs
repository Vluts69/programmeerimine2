using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Auto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.auto
{
    public class deleteautolistcommandhandler : IRequestHandler<Deleteautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public deleteautolistcommandhandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(Deleteautocommand request, CancellationToken cancellationToken)
        {
            await _dbContext.Autod
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync();

            await _dbContext.Autod
                .Where(list => list.Id == request.Id)
                .ExecuteDeleteAsync();

            return new OperationResult();
        }
    }
}
