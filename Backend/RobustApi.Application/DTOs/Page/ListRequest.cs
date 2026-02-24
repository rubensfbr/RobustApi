
namespace RobustApi.Application.DTOs.Page
{
    public static class ListRequest
    {
        public static (int skip, int take) GetPages(int page = 1, int itensByPage = 10)
        {
            // Cálculo do Skip: (Pagina 1 - 1) * 10 = 0 | (Pagina 2 - 1) * 10 = 10
            int skip = (page - 1) * itensByPage;
            int take = itensByPage;
            return (skip, take);
        }
    }
}
