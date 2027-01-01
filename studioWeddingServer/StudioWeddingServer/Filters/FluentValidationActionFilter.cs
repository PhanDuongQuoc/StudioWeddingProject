using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StudioWeddingServer.Filters;

/// <summary>
/// Tự động chạy FluentValidation (hỗ trợ async) cho mọi Action argument có đăng ký IValidator&lt;T&gt;.
/// Khi dữ liệu không hợp lệ, ném ValidationException để GlobalExceptionMiddleware trả về HTTP 400 thống nhất.
/// </summary>
public class FluentValidationActionFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public FluentValidationActionFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var (_, argument) in context.ActionArguments)
        {
            if (argument == null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (_serviceProvider.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }

        await next();
    }
}

