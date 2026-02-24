
using RobustApi.Application.DTOs.Page;
using RobustApi.Application.DTOs.PageResponse;
using RobustApi.Application.DTOs.Product.GetList;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.GetList
{
    public class GetProductListUsecase(IProductsRepository repository)
    {
        private readonly IProductsRepository _repository = repository;

        public async Task<ListResponse<ListProductsResponse>> ExecuteAsync(
            int pages,
            int itemsByPage,
            CancellationToken ct)
        {
            var (skip, take) = ListRequest.GetPages(pages, itemsByPage);

            var list = await _repository.GetAllProduct(skip, take, ct);

            var listDto = list.Select(p => new ListProductsResponse(p.Name, p.Price, p.Quantity));

            return new ListResponse<ListProductsResponse>(listDto, pages, 0);
        }
    }
}
