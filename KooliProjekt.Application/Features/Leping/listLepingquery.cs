using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;


namespace KooliProjekt.Application.Features.leping
{
    public class ListLepingQuery
        : IRequest<OperationResult<PagedResult<KooliProjekt.Application.Data.Leping?>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }


}
