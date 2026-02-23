using RobustApi.Application.DTOs.Product.Add;
using RobustApi.Application.DTOs.User.Register;
using RobustApi.Domain.Entities;

namespace RobustApi.Application.Mapping
{
    public class ProductMapping
    {
        public static AddProductResponse ProductToResponse(Product product) => new(product.Name);

        public static Product RequestToProduct(AddProductRequest request)
        {
            return new Product
            {
                Name = request.Name,
                Price = request.Price,
                Quantity = request.Quantity
            };
          
        }
    }

}
