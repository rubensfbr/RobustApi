using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RobustApi.Application.DTOs.Error;
using RobustApi.Application.DTOs.User.ListUsers;
using RobustApi.Application.DTOs.User.Login;
using RobustApi.Application.DTOs.User.Register;
using RobustApi.Application.DTOs.User.Update;
using RobustApi.Application.Usecases.User.ListUsers;
using RobustApi.Application.Usecases.User.Login;
using RobustApi.Application.Usecases.User.Register;
using RobustApi.Application.Usecases.User.Update;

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
                var response = await useCase.ExecuteAsync(page, items, ct);

                return Results.Ok(response);
            })
                .RequireAuthorization() // Protege a listagem com JWT
                .Produces<ListUsersResponse>(StatusCodes.Status200OK)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            userRoute.MapPut("", async (
                UpdateUserRequest request,
                UpdateUserUsecase usecase,
                CancellationToken ct) =>
            {
                await usecase.Execute(request, ct);

                return Results.NoContent();
            })
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent)
                .Produces<ResponseErrorJson>(StatusCodes.Status400BadRequest);
        }
    }
}
