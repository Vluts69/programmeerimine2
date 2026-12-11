using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

using Microsoft.EntityFrameworkCore;


using System.Linq;

using System.Threading;

using System.Threading.Tasks;


namespace KooliProjekt.Application.Features.Tootajad
{
    public class GetTootajadQueryHandler
       : IRequestHandler<GettootajaQuery, OperationResult<TootajaDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetTootajadQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<TootajaDto>> Handle(
            GettootajaQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<TootajaDto>();

            result.Value = await _context.Tootajad
                .AsNoTracking()
                .Where(tootaja => tootaja.Id == request.Id)
                .Select(tootaja => new TootajaDto
                {
                    Id = tootaja.Id,
                    Nimi = tootaja.Nimi,
                    Kasutaja = tootaja.Kasutaja,
                    Roll = tootaja.Roll,
                    UserName = tootaja.UserName,
                    IsAdmin = tootaja.IsAdmin
                   
                })
                .FirstOrDefaultAsync(cancellationToken);


            return result;
        }
    }
}
