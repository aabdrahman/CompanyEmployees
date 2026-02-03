using Contracts;
using Entities.ErrorModels;
using Entities.Exceptions;
using LoggerService;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace CompanyEmployees;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILoggerManager _loggerManager;

    public GlobalExceptionHandler(ILoggerManager loggerManager)
    {
        _loggerManager = loggerManager;
    }
    
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        httpContext.Response.ContentType = "application/json";

        var contextFeature = httpContext.Features.Get<IExceptionHandlerFeature>();
        if (contextFeature != null)
        {
            httpContext.Response.StatusCode = contextFeature.Error switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };


            _loggerManager.LogError($"Something went wrong: {exception.Message}");

            await httpContext.Response.WriteAsync(new ErrorModel()
            {
                StatusCode = httpContext.Response.StatusCode,
                ErrorMessage = contextFeature.Error.Message

            }.ToString());

        }

        return true;
        //throw new NotImplementedException();
    }
}