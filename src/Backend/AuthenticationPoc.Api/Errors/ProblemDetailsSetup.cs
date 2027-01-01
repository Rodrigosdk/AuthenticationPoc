using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using AuthenticationPoc.Api.Observability;
using AuthenticationPoc.Exception;

namespace AuthenticationPoc.Api.Errors;

public static class ProblemDetailsSetup
{
    public const string ErrorsKey = "errors";
    public const string TraceIdKey = "traceId";

    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;

            problem.Instance ??= context.HttpContext.Request.Path;
            problem.Extensions[TraceIdKey] = CorrelationId.Get(context.HttpContext);

            if (problem is not HttpValidationProblemDetails && !problem.Extensions.ContainsKey(ErrorsKey))
                problem.Extensions[ErrorsKey] = new List<string>
                    { problem.Detail ?? problem.Title ?? ResourcesMessageException.UNKNOWN_ERROR };
        });

        services.PostConfigure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(error => error.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message))
                .Distinct()
                .ToList();

            if (errors.Count == 0)
                errors.Add(ResourcesMessageException.INVALID_REQUEST);

            var problem = context.HttpContext.RequestServices
                .GetRequiredService<ProblemDetailsFactory>()
                .CreateProblemDetails(context.HttpContext, StatusCodes.Status400BadRequest);
            problem.Extensions[ErrorsKey] = errors;

            return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        });

        return services;
    }

    public static WebApplication UseErrorHandling(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        return app;
    }
}
