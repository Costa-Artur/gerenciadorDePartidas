using GerenciadorDePartidas.Api.Extensions;
using GerenciadorDePartidas.Api.Utils;
using GerenciadorDePartidas.Domain.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GerenciadorDePartidas.Api.Controllers;

[ApiController]
public class MainController(IValidationNotification validationNotification): ControllerBase
{
    private const string CONTENT_TYPE = "application/problem+json";

    private readonly IValidationNotification _validationNotification = validationNotification;
    private const int MAX_PAGE_SIZE = 100;
    protected const int DEFAULT_PAGE_SIZE = 10;

    protected int HandlePageSize(int pageSize) => pageSize > MAX_PAGE_SIZE ? MAX_PAGE_SIZE : pageSize;
    
    private ActionResult HandleRequestError()
    {
        ModelState.ConfigureModelState(_validationNotification.Notifications);
            
        return _validationNotification.ErrorType switch
        {
            ErrorType.Validation => UnprocessableEntity(ModelState),
            ErrorType.NotFound => NotFound(ModelState),
            ErrorType.BadRequest => BadRequest(ModelState),
            ErrorType.BadGateway => BadGateway(ModelState),
            ErrorType.ServiceUnavailable => ServiceUnavailable(ModelState),
            ErrorType.Unauthorized => Unauthorized(null),
            _ => StatusCode(StatusCodes.Status418ImATeapot),
        };
    }
    
    protected ObjectResult BadGateway(ModelStateDictionary modelState)
    {
        ValidationProblemDetails validationProblemDetails = ValidationProblemDetailsBuilder
            .Create(HttpContext, modelState)
            .StatusCode(StatusCodes.Status502BadGateway)
            .Title("An error occurred while processing the request.")
            .Type("https://api.allog.app/bad-gateway")
            .Detail("See the errors field for details.");

        return new ObjectResult(validationProblemDetails)
        {
            StatusCode = StatusCodes.Status502BadGateway,
            ContentTypes = { CONTENT_TYPE }
        };
    }

    protected ObjectResult ServiceUnavailable(ModelStateDictionary modelState)
    {
        ValidationProblemDetails validationProblemDetails = ValidationProblemDetailsBuilder
            .Create(HttpContext, modelState)
            .StatusCode(StatusCodes.Status503ServiceUnavailable)
            .Title("An error occurred while processing the request.")
            .Type("https://api.allog.app/service-unavailable")
            .Detail("See the errors field for details.");

        return new ObjectResult(validationProblemDetails)
        {
            StatusCode = StatusCodes.Status503ServiceUnavailable,
            ContentTypes = { CONTENT_TYPE }
        };
    }
}