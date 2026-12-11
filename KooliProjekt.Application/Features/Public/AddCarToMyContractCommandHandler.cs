using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class AddCarToMyContractCommandHandler : IRequestHandler<AddCarToMyContractCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public AddCarToMyContractCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int>> Handle(AddCarToMyContractCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            if (string.IsNullOrWhiteSpace(request.Mark) || string.IsNullOrWhiteSpace(request.Mudel))
            {
                return result.AddError("Mark and model are required.");
            }

            if (string.IsNullOrWhiteSpace(request.Registreerimisnumber) || string.IsNullOrWhiteSpace(request.VIN))
            {
                return result.AddError("Registration number and VIN are required.");
            }

            var owner = userId.Value.ToString();

            var leping = await _dbContext.Lepingud
                .FirstOrDefaultAsync(l => l.Id == request.LepingId && l.UserId == owner);
            if (leping == null)
            {
                return result.AddError("Cannot find contract with ID " + request.LepingId);
            }

            if (leping.Grandtotal > 0 && leping.Makse >= leping.Grandtotal)
            {
                return result.AddError("This contract is already paid, cars cannot be added to it.");
            }

            var carExists = await _dbContext.Autod
                .AnyAsync(a => a.Registreerimisnumber == request.Registreerimisnumber || a.VIN == request.VIN);
            if (carExists)
            {
                return result.AddError("A car with this registration number or VIN is already in a contract.");
            }

            var auto = new Data.Auto();
            auto.Mark = request.Mark;
            auto.Mudel = request.Mudel;
            auto.Title = request.Mark + " " + request.Mudel;
            auto.Registreerimisnumber = request.Registreerimisnumber;
            auto.VIN = request.VIN;
            auto.LepingId = leping.Id;
            auto.UserId = userId.Value;

            _dbContext.Add(auto);
            await _dbContext.SaveChangesAsync();

            result.Value = auto.Id;

            return result;
        }
    }
}
