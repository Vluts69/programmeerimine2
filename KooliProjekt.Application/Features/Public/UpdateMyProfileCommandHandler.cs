using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            if (string.IsNullOrWhiteSpace(request.Nimi))
            {
                return result.AddPropertyError("Nimi", "Name is required.");
            }

            var user = await _dbContext.FindAsync<Tootaja>(userId.Value);
            if (user == null)
            {
                return result.AddError("Cannot find user.");
            }

            user.Nimi = request.Nimi;
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
