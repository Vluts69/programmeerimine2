using Azure.Core;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.auto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Tootajad
{
    internal class ListTootajadqueryHandler :
        IRequestHandler<ListTootajadQuery, OperationResult<PagedResult<TootajaDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTootajadqueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TootajaDto>>> Handle
            (ListTootajadQuery request, CancellationToken cancellationToken)
        {

            var result = new OperationResult<PagedResult<TootajaDto>>();
            result.Value = await _dbContext.Tootajad
                .AsNoTracking()
                .OrderByDescending(tootaja => tootaja.Id)
                .Select(tootaja => new TootajaDto
                {
                    Id = tootaja.Id,   
                    Nimi = tootaja.Nimi,
                    Kasutaja = tootaja.Kasutaja,
                    Roll = tootaja.Roll,
                    UserName = tootaja.UserName,
                    IsAdmin = tootaja.IsAdmin
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}