using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.leping;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;

using System.Threading.Tasks;
namespace KooliProjekt.Application.Features.Leping
{
    public class GetLepingQueryHandler
        : IRequestHandler<
            GetLepingQuery, OperationResult<LepingListDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetLepingQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LepingListDto> Handle(
            GetLepingQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<LepingListDto>();

            result.Value = await _context.Lepingud
                .AsNoTracking()
                .Where(leping => leping.Id == request.Id)
                .Select(leping   => new LepingListDto
                {
                    Id = leping.Id,
                    Too = leping.Too,
                    Kirjeldus = leping.Kirjeldus,
                    Grandtotal = leping.Grandtotal,
                    UserName = leping.User.UserName

                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}