namespace IMTP.Application.Features.Inventory.Commands.Adjustment.CreateAdjustmentRequest
{
    using FluentValidation;

    public class CreateAdjustmentRequestValidator
        : AbstractValidator<CreateAdjustmentRequestCommand>
    {
        public CreateAdjustmentRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty();

            RuleFor(x => x.LocationId)
                .NotEmpty();

            RuleFor(x => x.Quantity)
                .NotEqual(0)
                .WithMessage("Quantity cannot be zero.");

            RuleFor(x => x.Reason)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.RequestedBy)
                .NotEmpty();
        }
    }

}
