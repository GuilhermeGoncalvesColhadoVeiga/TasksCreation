using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TasksCreation.Presentation.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            // Percorre todos os parâmetros da Action
            foreach (var argument in context.ActionArguments.Values)
            {
                // Ignora parâmetros nulos
                if (argument is null)
                    continue;

                // Descobre o tipo do objeto (CreateTaskRequest, UpdateTaskRequest, etc.)
                Type argumentType = argument.GetType();

                // Monta o tipo IValidator<T>
                Type validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

                // Procura esse Validator no DI
                object? validator = context.HttpContext.RequestServices.GetService(validatorType);

                // Se não existir Validator, continua normalmente
                if (validator is null)
                    continue;

                // Usa dynamic para chamar ValidateAsync
                dynamic dynamicValidator = validator;

                ValidationResult result = await dynamicValidator.ValidateAsync((dynamic)argument);

                // Se houver erro, retorna 400 e para aqui
                if (!result.IsValid)
                {
                    context.Result = new BadRequestObjectResult(result.Errors);
                    return;
                }
            }

            // Se chegou aqui, está tudo válido
            await next();
        }
    }
}