using BarberBoss.Application.UseCases.Billings.GetById;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception.ExceptionsBase;
using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using Shouldly;

namespace UseCases.Test.Billings.GetById;

public class GetBillingByIdUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var billing = BillingBuilder.Build(loggedUser);

        var useCase = CreateUseCase(loggedUser, billing);

        var result = await useCase.Execute(billing.Id);

        result.ShouldNotBeNull();
        long expected = billing.Id;
        long actual = result.Id;
        actual.ShouldBe(expected);
        result.Title.ShouldBe(billing.Title);
        result.Description.ShouldBe(billing.Description);
        result.Date.ShouldBe(billing.Date);
        result.Amount.ShouldBe(billing.Amount);
        result.PaymentType.ShouldBe((BarberBoss.Communication.Enums.PaymentType)billing.PaymentType);
    }

    [Fact]
    public async Task Error_Billing_Not_Found()
    {
        var loggedUser = UserBuilder.Build();

        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(id: 1000);

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.ShouldSatisfyAllConditions(
            () => result.GetErrors().Count().ShouldBe(1),
            () => result.GetErrors().ShouldContain("Billing not found.")
        );
    }

    private GetBillingByIdUseCase CreateUseCase(User user, Billing? billing = null)
    {
        var repository = new BillingsReadOnlyRepositoryBuilder().GetById(user, billing).Build();
        var mapper = MapperBuilder.Build();
        var loggedUser = LoggedUserBuilder.Build(user);

        return new GetBillingByIdUseCase(repository, mapper, loggedUser);
    }
}