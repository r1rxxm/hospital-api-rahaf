using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Exceptions
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ApiExceptionHandler> _logger;
        public ApiExceptionHandler(
            ILogger<ApiExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (status, title) = exception switch
            {
                ConflictException =>
                    (StatusCodes.Status409Conflict, "Conflict"),
                // 2601 / 2627 = SQL Server "duplicate key" errors.
                DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                UnauthorizedAccessException =>
                    (StatusCodes.Status401Unauthorized, "Unauthorized"),

                KeyNotFoundException =>
                    (StatusCodes.Status404NotFound, "Not Found"),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest, "Bad Request"),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal Server Error")
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred.");
            }

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred. Please try again later."
                    : exception is DbUpdateException
                        ? "A record with the same unique value already exists."
                        : exception.Message,

                Instance = context.Request.Path
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(
                problem,
                cancellationToken);

            return true;
        }
    }
}