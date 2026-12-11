using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class StartContractCommandHandler : IRequestHandler<StartContractCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public StartContractCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int>> Handle(StartContractCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            if (string.IsNullOrWhiteSpace(request.Too))
            {
                return result.AddPropertyError("Too", "Work is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Kirjeldus))
            {
                return result.AddPropertyError("Kirjeldus", "Description is required.");
            }

            var leping = new Data.Leping();
            leping.Too = request.Too;
            leping.Title = request.Too;
            leping.Kirjeldus = request.Kirjeldus;
            leping.Makse = 0;
            leping.Grandtotal = 0;
            leping.UserId = userId.Value.ToString();

            _dbContext.Add(leping);
            await _dbContext.SaveChangesAsync();

            result.Value = leping.Id;

            return result;
        }
    }
}
