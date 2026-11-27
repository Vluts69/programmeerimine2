using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Features.leping;
using KooliProjekt.Application;
using MediatR;
using KooliProjekt.Application.Dto;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.leping
{
    public class ListLepingQueryHandler
        : IRequestHandler<ListLepingQuery, OperationResult<PagedResult<LepingListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListLepingQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<LepingListDto>>> Handle(
            ListLepingQuery request,
            CancellationToken cancellationToken)
        {





            var result =
                new OperationResult<PagedResult<LepingListDto>>();

            result.Value = await _dbContext.Lepingud
               .AsNoTracking()
               .OrderByDescending(Leping => Leping.Id)
               .Select(Leping => new LepingListDto
               {
                   Id = Leping.Id,
                   Too = Leping.Too,
                   Kirjeldus = Leping.Kirjeldus,
                   Grandtotal = Leping.Grandtotal
               })
               .GetPagedAsync(request.Page, request.PageSize);

            return result;

        }
    }
}