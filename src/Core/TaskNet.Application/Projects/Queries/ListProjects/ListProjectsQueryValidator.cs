using FluentValidation;

namespace TaskNet.Application.Projects.Queries.ListProjects;

public sealed class ListProjectsQueryValidator : AbstractValidator<ListProjectsQuery>
{
    public ListProjectsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Page.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Page.Size).InclusiveBetween(1, 200);
        RuleFor(x => x.Status).Must(s => s is null || s is "Active" or "Archived")
            .WithMessage("Status must be Active or Archived.");
    }
}
