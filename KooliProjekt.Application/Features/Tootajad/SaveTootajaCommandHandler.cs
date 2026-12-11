using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tootajad
{
    public class SaveTootajaCommandHandler : IRequestHandler<SaveTootajaCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveTootajaCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveTootajaCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return result.AddPropertyError("UserName", "User name is required.");
            }

            var nameTaken = await _dbContext.Tootajad
                .AnyAsync(user => user.UserName == request.UserName && user.Id != request.Id);
            if (nameTaken)
            {
                return result.AddPropertyError("UserName", "This user name is already taken.");
            }

            var user = new Tootaja();

            if (request.Id == 0)
            {
                if (string.IsNullOrEmpty(request.Password))
                {
                    return result.AddPropertyError("Password", "Password is required for a new user.");
                }

                _dbContext.Add(user);
            }
            else
            {
                user = await _dbContext.FindAsync<Tootaja>(request.Id);
                if (user == null)
                {
                    return result.AddError("Cannot find user with ID " + request.Id);
                }
            }

            user.Nimi = request.Nimi;
            user.Kasutaja = request.UserName;
            user.UserName = request.UserName;
            user.Roll = request.Roll;
            user.IsAdmin = request.IsAdmin;

            // on update an empty password means "keep the old password"
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password);
            }

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
