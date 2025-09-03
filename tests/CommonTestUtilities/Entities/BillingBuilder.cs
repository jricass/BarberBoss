using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using Bogus;

namespace CommonTestUtilities.Entities;

public class BillingBuilder
{
    public static List<Billing> Collection(User user, uint count = 2)
    {
        var list = new List<Billing>();

        if (count == 0)
            count = 1;

        var billingId = 1;

        for (int i = 0; i < count; i++)
        {
            var billing = Build(user);
            billing.Id = billingId++;

            list.Add(billing);
        }

        return list;
    }

    public static Billing Build(User user)
    {
        return new Faker<Billing>()
            .RuleFor(u => u.Id, _ => 1)
            .RuleFor(u => u.Title, faker => faker.Commerce.ProductName())
            .RuleFor(u => u.Description, faker => faker.Commerce.ProductDescription())
            .RuleFor(u => u.Date, faker => faker.Date.Past())
            .RuleFor(u => u.Amount, faker => faker.Random.Decimal(min: 1, max: 1000))
            .RuleFor(u => u.PaymentType, faker => faker.PickRandom<PaymentType>())
            .RuleFor(u => u.UserId, _ => user.Id);
    }
}