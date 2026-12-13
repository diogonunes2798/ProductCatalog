using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Api.Common;

namespace ProductCatalog.Api.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult ProblemFrom(Error error)
    {
        if (error.Type == ErrorType.Validation)
        {
            ModelState.AddModelError(error.Field ?? string.Empty, error.Message);
            return ValidationProblem(ModelState);
        }

        return error.Type switch
        {
            ErrorType.NotFound => Problem(statusCode: StatusCodes.Status404NotFound, title: "Resource not found", detail: error.Message),
            ErrorType.Conflict => Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: error.Message),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}