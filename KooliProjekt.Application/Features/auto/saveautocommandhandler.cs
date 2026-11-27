using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

<<<<<<< HEAD
namespace KooliProjekt.Application.Features.Auto
{
    public class Saveautocommandhandler : IRequestHandler<Saveautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public Saveautocommandhandler(ApplicationDbContext dbContext)
=======
namespace KooliProjekt.Application.Features.auto
{
    public class saveautocommandhandler : IRequestHandler<Saveautocommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public saveautocommandhandler(ApplicationDbContext dbContext)
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(Saveautocommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

<<<<<<< HEAD
            var userExists = await _dbContext.Tootajad
=======
            var userExists = await _dbContext.Autod
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

<<<<<<< HEAD
            var list = new Tootaja();
=======
            var list = new Auto();
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6

            if (request.Id == 0)
            {
                _dbContext.Add(list);
            }
            else
            {
<<<<<<< HEAD
                list = await _dbContext.FindAsync<Tootaja>(request.Id);
            }

            list.Id = request.Id;
            list.Roll = request.Title;
=======
                list = await _dbContext.FindAsync<Auto>(request.Id);
            }

            list.Mark = request.Title;
            list.Id = request.UserId;
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
