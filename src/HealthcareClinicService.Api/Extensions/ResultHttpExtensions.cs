using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Api.Extensions;
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult(this Result result) => result.IsSuccess ? Results.NoContent() : Results.Problem(result.Error, statusCode: result.StatusCode);
    public static IResult ToHttpResult<T>(this Result<T> result) => result.IsSuccess ? Results.Ok(result.Value) : Results.Problem(result.Error, statusCode: result.StatusCode);
    public static IResult ToCreatedResult<T>(this Result<T> result, string routeName, object? routeValues) => result.IsSuccess ? Results.CreatedAtRoute(routeName, routeValues, result.Value) : Results.Problem(result.Error, statusCode: result.StatusCode);
}