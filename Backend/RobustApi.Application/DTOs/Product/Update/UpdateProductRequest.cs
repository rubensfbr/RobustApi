
namespace RobustApi.Application.DTOs.Product.Update
{
    public record UpdateProductRequest(int id, string Name, double Price, int Quantity);
}
