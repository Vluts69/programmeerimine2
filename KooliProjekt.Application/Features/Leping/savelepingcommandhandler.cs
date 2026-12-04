using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Leping
{
    public class SaveLepingCommandHandler : IRequestHandler<SaveLepingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveLepingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveLepingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _dbContext.Autod
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var list = new KooliProjekt.Application.Data.Leping();

            if (request.Id == 0)
            {
                _dbContext.Add(list);
            }
            else
            {
                list = await _dbContext.FindAsync<KooliProjekt.Application.Data.Leping>(request.Id);
            }

            list.Too = request.Title;
            list.Id = request.UserId;

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
