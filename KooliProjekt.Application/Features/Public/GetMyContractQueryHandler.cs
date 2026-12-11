using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyContractQueryHandler : IRequestHandler<GetMyContractQuery, OperationResult<LepingListDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetMyContractQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<LepingListDto>> Handle(GetMyContractQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<LepingListDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var owner = userId.Value.ToString();

            // a contract of another user is not found (Value stays null)
            result.Value = await _dbContext.Lepingud
                .AsNoTracking()
                .Where(leping => leping.Id == request.Id && leping.UserId == owner)
                .Select(leping => new LepingListDto
                {
                    Id = leping.Id,
                    Too = leping.Too,
                    Makse = leping.Makse,
                    Kirjeldus = leping.Kirjeldus,
                    Grandtotal = leping.Grandtotal,
                    Items = leping.Items.Select(auto => new AutoListDto
                    {
                        Id = auto.Id,
                        Mark = auto.Mark,
                        Mudel = auto.Mudel,
                        Registreerimisnumber = auto.Registreerimisnumber,
                        VIN = auto.VIN
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
