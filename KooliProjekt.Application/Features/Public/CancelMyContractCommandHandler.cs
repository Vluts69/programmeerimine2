using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class CancelMyContractCommandHandler : IRequestHandler<CancelMyContractCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public CancelMyContractCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(CancelMyContractCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var owner = userId.Value.ToString();

            var leping = await _dbContext.Lepingud
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.UserId == owner);
            if (leping == null)
            {
                return result.AddError("Cannot find contract with ID " + request.Id);
            }

            if (leping.Makse > 0)
            {
                return result.AddError("A contract that has been paid cannot be cancelled.");
            }

            // the cars of the contract are deleted together with it
            _dbContext.Remove(leping);
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
