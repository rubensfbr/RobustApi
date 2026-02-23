using Microsoft.AspNetCore.Mvc;
using RobustApi.Application.DTOs.Error;
using RobustApi.Application.DTOs.User.ListUsers;
using RobustApi.Application.DTOs.User.Login;
using RobustApi.Application.DTOs.User.Register;
using RobustApi.Application.Usecases.User.ListUsers;
using RobustApi.Application.Usecases.User.Login;
using RobustApi.Application.Usecases.User.Register;

namespace RobustApi.Api.Routes
{
    public class UserRoutes
    {
        public static void Routes(WebApplication app)
        {
            var userRoute = app.MapGroup("user");


            userRoute.MapPost("register", async (
                RequestRegisterUser request,
                RegisterUserUsecase useCase,
                CancellationToken ct) =>
            {
                var response = await useCase.ExecutarAsync(request, ct);
                return Results.Created(string.Empty, response);
            })
                .Produces<ResponseRegisterUser>(StatusCodes.Status201Created)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            userRoute.MapPost("/login", async (
                LoginRequest req, 
                LoginUserUseCase useCase, 
                CancellationToken ct) =>
            {
                var response = await useCase.ExecutarAsync(req, ct);
                return Results.Created(string.Empty, response);
            })
                .Produces<LoginResponse>(StatusCodes.Status201Created)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            userRoute.MapGet("", async (
                [FromQuery] int page,
                [FromQuery] int items,
                [FromServices] ListUsersUseCase useCase,
                CancellationToken ct) =>
            {
                var request = new ListUsersRequest(page, items);
                var response = await useCase.ExecuteAsync(request, ct);

                return Results.Ok(response);
            })
                .RequireAuthorization() // Protege a listagem com JWT
                .Produces<ListUsersResponse>(StatusCodes.Status200OK)
                 .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);
        }
    }
}
