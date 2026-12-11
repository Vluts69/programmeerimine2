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
    public class SaveAutocCmmandCandler : IRequestHandler<Saveautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveAutocCmmandCandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(Saveautocommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _dbContext.Tootajad
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var lepingExists = await _dbContext.Lepingud
                .AnyAsync(leping => leping.Id == request.LepingId);
            if (!lepingExists)
            {
                return result.AddPropertyError("LepingId", "Cannot find contract with ID " + request.LepingId);
            }

            var auto = new Data.Auto();

            if (request.Id == 0)
            {
                _dbContext.Add(auto);
            }
            else
            {
                auto = await _dbContext.FindAsync<Data.Auto>(request.Id);
                if (auto == null)
                {
                    return result.AddError("Cannot find car with ID " + request.Id);
                }
            }

            auto.Title = request.Title;
            auto.Mark = request.Mark;
            auto.Mudel = request.Mudel;
            auto.Registreerimisnumber = request.Registreerimisnumber;
            auto.VIN = request.VIN;
            auto.LepingId = request.LepingId;
            auto.UserId = request.UserId;

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
