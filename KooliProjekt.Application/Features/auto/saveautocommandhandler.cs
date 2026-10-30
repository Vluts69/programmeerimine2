using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.auto
{
    public class saveautocommandhandler : IRequestHandler<Saveautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public saveautocommandhandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(Saveautocommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _dbContext.Autod
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var list = new Auto();

            if (request.Id == 0)
            {
                _dbContext.Add(list);
            }
            else
            {
                list = await _dbContext.FindAsync<Auto>(request.Id);
            }

            list.Mark = request.Title;
            list.Id = request.UserId;

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
