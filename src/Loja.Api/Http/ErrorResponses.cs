using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Api.Http;

public sealed record ErroDaApi(string Codigo, string Mensagem);

internal static class ErrorResponses
{
    public static IResult ToHttpResult(this Error error) =>
        Results.Json(new ErroDaApi(error.Code, error.Message), statusCode: error.Type switch
        {
            ErrorType.NaoEncontrado => StatusCodes.Status404NotFound,
            ErrorType.Conflito => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        });

    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess) =>
        result.IsFailure ? result.Error!.ToHttpResult() : onSuccess(result.Value);

    public static IResult ToNoContent<T>(this Result<T> result) =>
        result.IsFailure ? result.Error!.ToHttpResult() : Results.NoContent();
}
