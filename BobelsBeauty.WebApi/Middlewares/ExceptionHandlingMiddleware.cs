using System.Text.Json;
using BobelsBeauty.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Une erreur est survenue: {Message}", exception.Message);
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var problemDetails = exception switch
        {
            EntityNotFoundException ex => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Ressource introuvable",
                Detail = ex.Message
            },

            SlotNotAvailableException ex => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflit",
                Detail = ex.Message
            },

            InsufficientStockException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Stock insuffisant",
                Detail = ex.Message
            },

            BusinessRuleViolationException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Violation de règle métier",
                Detail = ex.Message
            },

            DomainException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Erreur de domaine",
                Detail = ex.Message
            },

            ValidationException ex => CreateValidationProblemDetails(ex),

            UnauthorizedAccessException ex => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Non autorisé",
                Detail = ex.Message
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erreur interne du serveur",
                Detail = "Une erreur inattendue s'est produite."
            }
        };

        context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(problemDetails, problemDetails.GetType(), options);
        await context.Response.WriteAsync(json);
    }

    private static ValidationProblemDetails CreateValidationProblemDetails(ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = "Erreur de validation",
            Detail = "Un ou plusieurs champs sont invalides."
        };
    }
}
