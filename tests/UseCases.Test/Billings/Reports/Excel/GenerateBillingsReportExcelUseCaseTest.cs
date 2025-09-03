using BarberBoss.Application.UseCases.Billings.Reports.PDF;
using BarberBoss.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Repositories;
using Shouldly;

namespace UseCases.Test.Billings.Reports.Excel;

public class GenerateBillingsReportExcelUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var billings = BillingBuilder.Collection(loggedUser);

        var useCase = CreateUseCase(loggedUser, billings);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        result.ShouldNotBeEmpty();
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task Success_Empty()
    {
        var loggedUser = UserBuilder.Build();

        var useCase = CreateUseCase(loggedUser, new List<Billing>());

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        result.ShouldBeEmpty();
    }

    private GenerateBillingsReportExcelUseCase CreateUseCase(User user, List<Billing> billings)
    {
        var repository = new BillingsReadOnlyRepositoryBuilder().FilterByMonth(user, billings).Build();
        var loggedUser = LoggedUserBuilder.Build(user);

        return new GenerateBillingsReportExcelUseCase(repository, loggedUser);
    }
}