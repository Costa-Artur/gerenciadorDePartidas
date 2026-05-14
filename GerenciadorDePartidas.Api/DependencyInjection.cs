namespace GerenciadorDePartidas.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => {}, AppDomain.CurrentDomain.GetAssemblies());
        return services;
    }
}