using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using MediatR;
using System;
using KooliProjekt.Application.Infrastructure.Results;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;


namespace KooliProjekt.Application.Features.leping
{
    public class GetLepingQuery : IRequest<OperationResult<LepingListDto>>
    {
        public int Id { get; set; }
    }
}