using FluentValidation;
using GameStore.Application.Features.Addresses.Requests.Queries;

namespace GameStore.Application.Validators.Requests.Addresses.Queries
{
    public class ReadAddressAllRequestValidator : AbstractValidator<ReadAddressAllRequest>
    {
        public ReadAddressAllRequestValidator()
        {
            //RuleFor(readAddressAllRequest => readAddressAllRequest.)
            //    .GreaterThan(0)
            //    .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
