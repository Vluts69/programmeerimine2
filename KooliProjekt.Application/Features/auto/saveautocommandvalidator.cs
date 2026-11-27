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
                //.Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Title)
                //.Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Title)
                .CustomAsync(async (title, context, cancellationToken) =>
                {
                    var instance = context.InstanceToValidate;

                    var exists = await dbContext
                        .Autod
                        .Where(x => x.Title == instance.Title &&
                                    x.UserId == instance.UserId &&
                                    x.Id != instance.Id)
                        .AnyAsync();

                    if (exists)
                    {
                        context.AddFailure("Title", "A todo list with the same title already exists.");
                    }
                });

            RuleFor(x => x.UserId)
                .GreaterThanOrEqualTo(1)
                .CustomAsync(async (userId, context, cancellationToken) =>
                {
                    var instance = context.InstanceToValidate;

                    var exists = await dbContext
                        .Tootajad
                        .Where(x => x.Id == instance.UserId)
                        .AnyAsync();

                    if (exists)
                    {
                        context.AddFailure("UserId", "The specified user does not exist.");
                    }
                });
        }
    }
}
