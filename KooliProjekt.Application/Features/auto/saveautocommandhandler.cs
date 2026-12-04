using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.auto;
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
                .AnyAsync(user => user.Id == request.Id);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.Id);
            }

            var list = new Tootaja();


            if (request.Id == 0)
            {
                _dbContext.Add(list);
            }
            else
            {

                list = await _dbContext.FindAsync<Tootaja>(request.Id);
            }

            list.Id = request.Id;
            list.Roll = request.Title;


            await _dbContext.SaveChangesAsync();

            return result;


        }
    }
}
