using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Features.leping;
using KooliProjekt.Application.Data;
using KooliProjekt.Application;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.leping
{
    public class ListLepingQueryHandler
        : IRequestHandler<ListLepingQuery, OperationResult<PagedResult<Leping>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListLepingQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<Leping>>> Handle(
            ListLepingQuery request,
            CancellationToken cancellationToken)
        {
            var result =
                new OperationResult<PagedResult<Leping>>();

            result.Value = await _dbContext.Lepingud
                .AsNoTracking()
                .OrderByDescending(leping => leping.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}