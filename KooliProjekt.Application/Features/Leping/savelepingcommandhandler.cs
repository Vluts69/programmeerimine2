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

            var userExists = await _dbContext.Tootajad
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
                if (list == null)
                {
                    return result.AddError("Cannot find contract with ID " + request.Id);
                }
            }

            list.Title = request.Title;
            list.Too = request.Too;
            list.Kirjeldus = request.Kirjeldus;
            list.Makse = request.Makse;
            list.Grandtotal = request.Grandtotal;
            list.UserId = request.UserId.ToString();

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
