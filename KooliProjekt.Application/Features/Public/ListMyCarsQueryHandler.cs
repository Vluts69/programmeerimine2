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
    public class ListMyCarsQueryHandler : IRequestHandler<ListMyCarsQuery, OperationResult<PagedResult<AutoListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ListMyCarsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<AutoListDto>>> Handle(ListMyCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AutoListDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var id = userId.Value;

            result.Value = await _dbContext.Autod
                .AsNoTracking()
                .Where(auto => auto.UserId == id)
                .OrderByDescending(auto => auto.Id)
                .Select(auto => new AutoListDto
                {
                    Id = auto.Id,
                    Mark = auto.Mark,
                    Mudel = auto.Mudel,
                    Registreerimisnumber = auto.Registreerimisnumber,
                    VIN = auto.VIN
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
