using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.auto
{
    public class DeleteautoCommandhandler : IRequestHandler<Deleteautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteautoCommandhandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(Deleteautocommand request, CancellationToken cancellationToken)
        {
            await _dbContext.Autod
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync();

            await _dbContext.Lepingud
                .Where(list => list.Id == request.Id)
                .ExecuteDeleteAsync();

            return new OperationResult();
        }
    }
}
