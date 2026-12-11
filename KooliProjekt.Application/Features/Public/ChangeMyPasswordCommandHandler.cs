using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyPasswordCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError("You must be signed in.");
            }

            if (string.IsNullOrEmpty(request.OldPassword))
            {
                return result.AddPropertyError("OldPassword", "The old password is required.");
            }

            if (string.IsNullOrEmpty(request.NewPassword) || request.NewPassword.Length < 6)
            {
                return result.AddPropertyError("NewPassword", "Password must be at least 6 characters long.");
            }

            var user = await _dbContext.FindAsync<Tootaja>(userId.Value);
            if (user == null)
            {
                return result.AddError("Cannot find user.");
            }

            if (!PasswordHelper.Verify(request.OldPassword, user.PasswordHash))
            {
                return result.AddPropertyError("OldPassword", "The old password is not correct.");
            }

            user.PasswordHash = PasswordHelper.Hash(request.NewPassword);
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
