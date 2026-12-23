using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MetodoMatematico.API.Filters
{
    public class ApiErrorResponseFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(
            ResultExecutingContext context,
            ResultExecutionDelegate next)
        {
            if (context.Result is ObjectResult { StatusCode: >= 400, Value: string message } objectResult)
            {
                context.Result = new ObjectResult(new
                {
                    sucesso = false,
                    mensagem = message
                })
                {
                    StatusCode = objectResult.StatusCode
                };
            }
            else if (context.Result is StatusCodeResult { StatusCode: >= 400 } statusCodeResult)
            {
                context.Result = new ObjectResult(new
                {
                    sucesso = false,
                    mensagem = statusCodeResult.StatusCode switch
                    {
                        401 => "Autenticação necessária ou credenciais inválidas.",
                        403 => "Você não tem permissão para executar esta operação.",
                        _ => "A solicitação não pôde ser concluída."
                    }
                })
                {
                    StatusCode = statusCodeResult.StatusCode
                };
            }

            await next();
        }
    }
}
