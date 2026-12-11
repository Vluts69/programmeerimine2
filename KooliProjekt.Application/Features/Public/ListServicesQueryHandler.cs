using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ListServicesQueryHandler : IRequestHandler<ListServicesQuery, OperationResult<PagedResult<ServiceDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListServicesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ServiceDto>>> Handle(ListServicesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ServiceDto>>();

            result.Value = await _dbContext.Autopargid
                .AsNoTracking()
                .OrderBy(autopark => autopark.Id)
                .Select(autopark => new ServiceDto
                {
                    Id = autopark.Id,
                    Staatus = autopark.Staatus,
                    Kirjeldus = autopark.Kirjeldus,
                    Toohind = autopark.Toohind,
                    Broneering = autopark.Broneering
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
