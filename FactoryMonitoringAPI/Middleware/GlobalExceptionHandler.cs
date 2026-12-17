using Microsoft.AspNetCore.Diagnostics;
using FactoryMonitoringAPI.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IProblemDetailsService problemDetailsService)
        {
            _logger = logger;
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                DbUpdateConcurrencyException => (
                    StatusCodes.Status409Conflict,
                    "Concurrency conflict.",
                    "This resource was modified by another operation. Reload it and retry."),
                MachineHasStatusHistoryException => (
                    StatusCodes.Status409Conflict,
                    "Machine deletion conflict.",
                    "This machine cannot be deleted because it has related status history or alarms."),
                AlarmAlreadyAcknowledgedException => (
                    StatusCodes.Status409Conflict,
                    "Alarm acknowledgement conflict.",
                    "This alarm has already been acknowledged."),
                UserManagementConflictException => (
                    StatusCodes.Status409Conflict,
                    "User management conflict.",
                    "The requested user change conflicts with the current user-management rules."),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.",
                    "The server encountered an unexpected error. Please try again later.")
            };

            if (statusCode == StatusCodes.Status409Conflict)
            {
                _logger.LogWarning(
                    exception,
                    "A conflict occurred while processing {Method} {Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }
            else
            {
                _logger.LogError(
                    exception,
                    "An unhandled exception occurred while processing {Method} {Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = statusCode;

            await _problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = detail,
                    Instance = httpContext.Request.Path
                }
            });

            return true;
        }
    }
}
