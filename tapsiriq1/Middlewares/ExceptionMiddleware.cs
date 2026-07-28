using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Threading.Tasks;
using Application.Exceptions;
using FluentValidation;

namespace tapsiriq1.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        // --- BU METOD DƏYİŞDİ (async Task və ValidationException əlavə edildi) ---
        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // 1. FLUENT VALIDATION XƏTALARI ÜÇÜN XÜSUSİ HANDELLEME
            if (exception is ValidationException validationEx)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                var errors = validationEx.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                });

                await context.Response.WriteAsync(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Validation failed.",
                    Errors = errors
                }.ToString());

                return;
            }
            // 2. QALAN CUSTOM EXCEPTIONLAR ÜÇÜN STANDART İDARƏETMƏ
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "Server daxilində gözlənilməz xəta baş verdi.";

            switch (exception)
            {
                case BadRequestException badRequest:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = badRequest.Message;
                    break;

                case UnauthorizedException:
                    statusCode = (int)HttpStatusCode.Unauthorized; // 401
                    message = exception.Message;
                    break;

                case NotFoundException:
                    statusCode = (int)HttpStatusCode.NotFound; // 404
                    message = exception.Message;
                    break;

                case ConflictException:
                    statusCode = (int)HttpStatusCode.Conflict; // 409
                    message = exception.Message;
                    break;

                case LockoutException lockoutEx:

                    context.Response.StatusCode =
                        (int)HttpStatusCode.BadRequest;


                    await context.Response.WriteAsync(
                        new ErrorDetails
                        {
                            StatusCode = 400,
                            Message = lockoutEx.Message,
                            FailedAttempts = lockoutEx.FailedAttempts,
                            LockoutEndDate = lockoutEx.LockoutEndDate,
                            Errors = null
                        }.ToString()
                    );

                    return;

                default:
                    // Sistemsəl xətalar (NullReference və s.)
                    message = exception.Message;
                    break;
            }
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(new ErrorDetails
            {
                StatusCode = statusCode,
                Message = message,
                Errors = null,
                LockoutEndDate = (exception as BadRequestException)?.LockoutEndDate
            }.ToString());
        }
    }
}