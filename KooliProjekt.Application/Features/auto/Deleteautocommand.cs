using KooliProjekt.Application.Behaviors;
<<<<<<< HEAD
=======
using KooliProjekt.Application.Infrastructure.Results;
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
<<<<<<< HEAD
using KooliProjekt.Application.Infrastructure.Results;


namespace KooliProjekt.Application.Features.Auto
=======

namespace KooliProjekt.Application.Features.auto
>>>>>>> 98d962cf666f94c1b39db337343dc29db42eb8a6
{
    public class Deleteautocommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
