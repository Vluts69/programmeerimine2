using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public RegisterCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            if (string.IsNullOrWhiteSpace(request.Nimi))
            {
                return result.AddPropertyError("Nimi", "Name is required.");
            }

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return result.AddPropertyError("UserName", "User name is required.");
            }

            if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            {
                return result.AddPropertyError("Password", "Password must be at least 6 characters long.");
            }

            var nameTaken = await _dbContext.Tootajad
                .AnyAsync(user => user.UserName == request.UserName);
            if (nameTaken)
            {
                return result.AddPropertyError("UserName", "This user name is already taken.");
            }

            var user = new Tootaja();
            user.Nimi = request.Nimi;
            user.Kasutaja = request.UserName;
            user.UserName = request.UserName;
            user.PasswordHash = PasswordHelper.Hash(request.Password);
            user.Roll = "Klient";
            user.IsAdmin = false;

            _dbContext.Add(user);
            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
