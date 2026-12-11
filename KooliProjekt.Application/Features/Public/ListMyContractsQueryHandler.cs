using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ListMyContractsQueryHandler : IRequestHandler<ListMyContractsQuery, OperationResult<PagedResult<LepingListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ListMyContractsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<LepingListDto>>> Handle(ListMyContractsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<LepingListDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            // Contract.UserId is a string
            var owner = userId.Value.ToString();

            result.Value = await _dbContext.Lepingud
                .AsNoTracking()
                .Where(leping => leping.UserId == owner)
                .OrderByDescending(leping => leping.Id)
                .Select(leping => new LepingListDto
                {
                    Id = leping.Id,
                    Too = leping.Too,
                    Makse = leping.Makse,
                    Kirjeldus = leping.Kirjeldus,
                    Grandtotal = leping.Grandtotal
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
