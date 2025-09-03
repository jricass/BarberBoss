using Microsoft.Extensions.Configuration;

namespace BarberBoss.Infrastructure.Extensions;

public static class ConfigurationExtensions
{
    /*
    A palavra-chave this no parâmetro 'this IConfiguration configuration'
    indica que um método de extensão está sendo criado para a interface
    IConfiguration. Agora qualquer objeto IConfiguration poderá utilizar
    esse método como se fizesse parte da própria interface.
    */
    public static bool IsTestEnvironment(this IConfiguration configuration)
    {
        return configuration.GetValue<bool>("InMemoryTest");
    }
}