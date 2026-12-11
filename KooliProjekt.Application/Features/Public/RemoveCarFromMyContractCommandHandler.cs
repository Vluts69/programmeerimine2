using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RemoveCarFromMyContractCommandHandler : IRequestHandler<RemoveCarFromMyContractCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public RemoveCarFromMyContractCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(RemoveCarFromMyContractCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var id = userId.Value;

            var auto = await _dbContext.Autod
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.UserId == id);
            if (auto == null)
            {
                return result.AddError("Cannot find car with ID " + request.Id);
            }

            var leping = await _dbContext.Lepingud
                .FirstOrDefaultAsync(l => l.Id == auto.LepingId);
            if (leping != null && leping.Grandtotal > 0 && leping.Makse >= leping.Grandtotal)
            {
                return result.AddError("The contract is already paid, the car cannot be removed.");
            }

            _dbContext.Remove(auto);
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
