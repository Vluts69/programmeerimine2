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
    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<TootajaDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetMyProfileQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<TootajaDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<TootajaDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            var id = userId.Value;
            result.Value = await _dbContext.Tootajad
                .AsNoTracking()
                .Where(tootaja => tootaja.Id == id)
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
