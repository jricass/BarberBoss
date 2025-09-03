using BarberBoss.Application.UseCases.Users.ChangePassword;
using CommonTestUtilities.Requests;
using Shouldly;
using Xunit;

namespace Validators.Tests.Users.ChangePassword;

public class ChangePasswordValidatorTest
{
    [Fact]
    public void Success()
    {
        var validator = new ChangePasswordValidator();

        var request = RequestChangePasswordJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Error_NewPassword_Empty(string newPassword)
    {
        var validator = new ChangePasswordValidator();

        var request = RequestChangePasswordJsonBuilder.Build();
        request.NewPassword = newPassword;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(
            () => result.Errors.Count().ShouldBe(1),
            () => result.Errors.ShouldContain(e => e.ErrorMessage.Equals("Sua senha deve ter no mínimo 8 caracteres, contento pelo menos uma letra maiúscula, uma minúscula, um número e um caractere especial (!, ?, *, ., @)"))
        );
    }
}