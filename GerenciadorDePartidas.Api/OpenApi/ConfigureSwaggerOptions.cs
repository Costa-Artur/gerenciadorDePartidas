using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GerenciadorDePartidas.Api.OpenApi;

internal sealed class ConfigureSwaggerOptions : IConfigureNamedOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;
    
    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateVersionInfo(description));
        }
    }

    public void Configure(string? name, SwaggerGenOptions options)
    {
        Configure(options);
    }

    private static OpenApiInfo CreateVersionInfo(ApiVersionDescription apiversionDescription)
    {
        var openApiInfo = new OpenApiInfo
        {
            Title = $"GerenciadorDePartidas.Api v{apiversionDescription.ApiVersion}",
            Version = apiversionDescription.ApiVersion.ToString(),
        };
        
        if(apiversionDescription.IsDeprecated)
        {
            openApiInfo.Description += " This API version has been deprecated.";
        }
        
        return openApiInfo;
    }
}