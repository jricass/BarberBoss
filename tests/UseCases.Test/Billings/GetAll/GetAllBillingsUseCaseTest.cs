using BarberBoss.Application.UseCases.Billings.GetAll;
using BarberBoss.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using Shouldly;

namespace UseCases.Test.Billings.GetAll;

public class GetAllBillingsUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var billings = BillingBuilder.Collection(loggedUser);

        var useCase = CreateUseCase(loggedUser, billings);

        var result = await useCase.Execute();

        result.ShouldNotBeNull();
        result.Billings.ShouldNotBeEmpty();
        result.Billings.ShouldNotBeNull();

        foreach (var billing in result.Billings)
        {
            billing.Id.ShouldBeGreaterThan(0);
            billing.Title.ShouldNotBeNullOrEmpty();
            billing.Amount.ShouldBeGreaterThan(0);
        }
    }

    private GetAllBillingsUseCase CreateUseCase(User user, List<Billing> billings)
    {
        var repository = new BillingsReadOnlyRepositoryBuilder().GetAll(user, billings).Build();
        var mapper = MapperBuilder.Build();
        var loggedUser = LoggedUserBuilder.Build(user);

        return new GetAllBillingsUseCase(repository, mapper, loggedUser);
    }
}