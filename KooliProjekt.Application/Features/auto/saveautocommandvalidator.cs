using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Features;
using KooliProjekt.Application.Features.Auto;
using KooliProjekt.Application.Features.auto;

namespace KooliProjekt.Application.Features.Auto
{
    public class Saveautocommandvalidator : AbstractValidator<Saveautocommand>
    {
        public Saveautocommandvalidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Mark)
                .NotEmpty()
                .MaximumLength(255);

            RuleFor(x => x.Mudel)
                .NotEmpty()
                .MaximumLength(255);

            RuleFor(x => x.Registreerimisnumber)
                .NotEmpty()
                .MaximumLength(255);

            RuleFor(x => x.VIN)
                .NotEmpty()
                .MaximumLength(255);

            RuleFor(x => x.UserId)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.LepingId)
                .GreaterThanOrEqualTo(1);
        }
    }
}
