
using RobustApi.Application.DTOs.Page;
using RobustApi.Application.DTOs.PageResponse;
using RobustApi.Application.DTOs.Product.GetList;
using RobustApi.Domain.Interfaces.Repositories;

namespace RobustApi.Application.Usecases.Product.GetList
{
    public class GetProductListUsecase(IProductRepository repository)
    {
        private readonly IProductRepository _repository = repository;

        public async Task<ListResponse<ProductResponse>> ExecuteAsync(
            int pages,
            int itemsByPage,
            CancellationToken ct)
        {
            var (skip, take) = ListRequest.GetPages(pages, itemsByPage);

            var list = await _repository.GetAllProduct(skip, take, ct);

            var listDto = list.Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Quantity));

            return new ListResponse<ProductResponse>(listDto, pages, 0);
        }
    }
}
