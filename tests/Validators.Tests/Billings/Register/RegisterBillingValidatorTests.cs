using BarberBoss.Application.UseCases;
using CommonTestUtilities.Requests;
using Shouldly;
using Xunit;

namespace Validators.Tests.Billings.Register;

public class RegisterBillingValidatorTests
{
    [Fact]
    public void Success()
    {
        // Arrange - Instâncias, tudo o que é necessário para realizar o teste.
        var validator = new BillingValidator();
        var request = RequestBillingJsonBuilder.Build();

        // Act - Etapa de validação. Execução do método.
        var result = validator.Validate(request);

        // Assert - Espera do resultado, no caso True.
        result.IsValid.ShouldBeTrue();
    }
}