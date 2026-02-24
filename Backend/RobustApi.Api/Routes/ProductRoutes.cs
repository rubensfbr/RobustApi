using Microsoft.AspNetCore.Mvc;
using RobustApi.Application.DTOs.Error;
using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.DTOs.Product.GetList;
using RobustApi.Application.Usecases.Product.Add;
using RobustApi.Application.Usecases.Product.GetById;
using RobustApi.Application.Usecases.Product.GetList;

namespace RobustApi.Api.Routes
{
    public class ProductRoutes
    {
        public static void Routes(WebApplication app)
        {
            var productRoute = app.MapGroup("product");

            productRoute.MapPost("", async (
                AddProductRequest request,
                AddProductUsercase usercase,
                CancellationToken ct) =>
            {
                var result = await usercase.Execute(request, ct);
                return Results.Created(string.Empty, result);

            })
                .RequireAuthorization()
                .Produces<AddProductResponse>(StatusCodes.Status201Created);


            productRoute.MapGet("", async (
                [FromQuery] int page,
                [FromQuery] int items,
                [FromServices] GetProductListUsecase usecase,
                CancellationToken ct) =>
            {
                var response = await usecase.ExecuteAsync(page, items, ct);

                return Results.Ok(response);
            })
                .RequireAuthorization() // Protege a listagem com JWT
                .Produces<ListProductsResponse>(StatusCodes.Status200OK)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            productRoute.MapGet("{id:int}", async (
                [FromRoute] int id,
                [FromServices] GetByIdProductUsecase usecase,
                CancellationToken ct) =>
            {
                var response = await usecase.Execute(id, ct);

                return Results.Ok(response);
            });


        }
    }
}
