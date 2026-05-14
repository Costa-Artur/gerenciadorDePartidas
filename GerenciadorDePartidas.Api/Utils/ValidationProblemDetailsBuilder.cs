using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GerenciadorDePartidas.Api.Utils;

internal sealed class ValidationProblemDetailsBuilder
{
    private readonly HttpContext _httpContext;
    private readonly ModelStateDictionary _modelState;
    private int _statusCode;
    private string _title = string.Empty;
    private string _type = string.Empty;
    private string _detail = string.Empty;


    private ValidationProblemDetailsBuilder(HttpContext httpContext, ModelStateDictionary modelState)
    {
        _httpContext = httpContext;
        _modelState = modelState;
    }

    public static ValidationProblemDetailsBuilder Create(HttpContext httpContext, ModelStateDictionary modelState)
        => new ValidationProblemDetailsBuilder(httpContext, modelState);

    public ValidationProblemDetailsBuilder StatusCode(int statusCode)
    {
        _statusCode = statusCode;
        return this;
    }

    public ValidationProblemDetailsBuilder Title(string title)
    {
        _title = title;
        return this;
    }

    public ValidationProblemDetailsBuilder Type(string type)
    {
        _type = type;
        return this;
    }

    public ValidationProblemDetailsBuilder Detail(string detail)
    {
        _detail = detail;
        return this;
    }


    public static implicit operator ValidationProblemDetails(ValidationProblemDetailsBuilder builder)
        => new(builder._modelState)
        {
            Status = builder._statusCode,
            Title = builder._title,
            Type = builder._type,
            Detail = builder._detail,
            Instance = builder._httpContext.Request.Path
        };
}