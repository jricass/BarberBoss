using System.Data;
using BarberBoss.Communication.Requests;
using FluentValidation;

namespace BarberBoss.Application.UseCases;

public class BillingValidator : AbstractValidator<RequestBillingJson>
{
    public BillingValidator()
    {
        RuleFor(billing => billing.Title).NotEmpty().WithMessage("The title cannot be empty.");
        RuleFor(billing => billing.Amount).GreaterThan(0).WithMessage("Amount must be greather than zero.");
        RuleFor(billing => billing.Date).LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Billings cannot be for the future.");
        RuleFor(billing => billing.PaymentType).IsInEnum().WithMessage("Payment type selected is invalid.");
    }
}