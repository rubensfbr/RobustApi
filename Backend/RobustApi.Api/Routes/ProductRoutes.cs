using Microsoft.AspNetCore.Mvc;
using RobustApi.Application.DTOs.Error;
using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.DTOs.Product.Delete;
using RobustApi.Application.DTOs.Product.GetList;
using RobustApi.Application.DTOs.Product.Update;
using RobustApi.Application.Usecases.Product.Add;
using RobustApi.Application.Usecases.Product.Delete;
using RobustApi.Application.Usecases.Product.GetById;
using RobustApi.Application.Usecases.Product.GetList;
using RobustApi.Application.Usecases.Product.Update;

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
                .Produces<ProductResponse>(StatusCodes.Status200OK)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            productRoute.MapGet("{id:int}", async (
                [FromRoute] int id,
                [FromServices] GetByIdProductUsecase usecase,
                CancellationToken ct) =>
            {
                var response = await usecase.Execute(id, ct);

                return Results.Ok(response);
            })
                .RequireAuthorization();


            productRoute.MapDelete("{id:int}", async (
                [FromRoute] int id,
                [FromServices] DeleteProductUsecase usecase,
                CancellationToken ct) =>
            {
                var response = await usecase.Execute(id, ct);

                return response.Success ? Results.NoContent() : Results.NotFound(response);
            })
                .RequireAuthorization()
                .Produces<DeleteProductResponse>(StatusCodes.Status204NoContent)
                .Produces<DeleteProductResponse>(StatusCodes.Status404NotFound)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);


            productRoute.MapPut("", async (
                UpdateProductRequest request,
                UpdateProductUsecase usecase,
                CancellationToken ct) =>
            {
                var response = await usecase.Execute(request, ct);

                return response.Success ? Results.NoContent() : Results.NotFound(response);
            })
                .RequireAuthorization()
                .Produces<UpdateProductResponse>(StatusCodes.Status204NoContent)
                .Produces<UpdateProductResponse>(StatusCodes.Status404NotFound)
                .Produces<ResponseErrorJson>(StatusCodes.Status401Unauthorized);

        }
    }
}
