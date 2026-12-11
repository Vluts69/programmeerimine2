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
    public class ListMyPaymentsQueryHandler : IRequestHandler<ListMyPaymentsQuery, OperationResult<PagedResult<LepingListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ListMyPaymentsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<LepingListDto>>> Handle(ListMyPaymentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<LepingListDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var owner = userId.Value.ToString();

            result.Value = await _dbContext.Lepingud
                .AsNoTracking()
                .Where(leping => leping.UserId == owner && leping.Makse > 0)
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
