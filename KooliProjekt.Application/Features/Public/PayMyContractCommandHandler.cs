using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class PayMyContractCommandHandler : IRequestHandler<PayMyContractCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public PayMyContractCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(PayMyContractCommand request, CancellationToken cancellationToken)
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

            if (leping.Grandtotal <= 0)
            {
                return result.AddError("There is nothing to pay for this contract.");
            }

            if (leping.Makse >= leping.Grandtotal)
            {
                return result.AddError("This contract is already paid.");
            }

            leping.Makse = leping.Grandtotal;
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
