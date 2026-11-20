using KooliProjekt.Application.Data;
using MediatR;
using KooliProjekt.Application.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Features.Autopark
{
    public class GetAutoparkQuery : IRequest<AutoListDto?>
    {
        public int Id { get; set; }
    }
}
