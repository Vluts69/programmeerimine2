using KooliProjekt.Application.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.Features.Tootajad
{
    public class GettootajaQuery : IRequest<OperationResult<TootajaDto>>
    {
        public int Id { get; set; }
    }
}
