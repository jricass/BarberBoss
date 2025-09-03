using BarberBoss.Application.UseCases.Billings.Update;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception.ExceptionsBase;
using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Requests;
using Shouldly;

namespace UseCases.Test.Billings.Update;

public class UpdateBillingUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestBillingJsonBuilder.Build();
        var billing = BillingBuilder.Build(loggedUser);

        var useCase = CreateUseCase(loggedUser, billing);

        var act = async () => await useCase.Execute(billing.Id, request);

        await act.ShouldNotThrowAsync();

        billing.Title.ShouldBe(request.Title);
        billing.Description.ShouldBe(request.Description);
        billing.Date.ShouldBe(request.Date);
        billing.Amount.ShouldBe(request.Amount);
        billing.PaymentType.ShouldBe((BarberBoss.Domain.Enums.PaymentType)request.PaymentType);
    }

    [Fact]
    public async Task Error_Tittle_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var billing = BillingBuilder.Build(loggedUser);

        var request = RequestBillingJsonBuilder.Build();
        request.Title = string.Empty;

        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(billing.Id, request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.ShouldSatisfyAllConditions(
            () => result.GetErrors().Count().ShouldBe(1),
            () => result.GetErrors().ShouldContain("The title cannot be empty.")
        );
    }

    [Fact]
    public async Task Error_Billig_Not_Found()
    {
        var loggedUser = UserBuilder.Build();

        var request = RequestBillingJsonBuilder.Build();

        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(id: 1000, request);

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.ShouldSatisfyAllConditions(
            () => result.GetErrors().Count().ShouldBe(1),
            () => result.GetErrors().ShouldContain("Billing not found.")
        );
    }

    private UpdateBillingUseCase CreateUseCase(User user, Billing? billing = null)
    {
        var repository = new BillingsUpdateOnlyRepositoryBuilder().GetById(user, billing).Build();
        var mapper = MapperBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var loggedUser = LoggedUserBuilder.Build(user);

        return new UpdateBillingUseCase(repository, unitOfWork, mapper, loggedUser);
    }
}