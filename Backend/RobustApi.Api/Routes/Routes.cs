namespace RobustApi.Api.Routes
{
    public static class Routes
    {
        public static void RoutesEndpoints(this WebApplication app)
        {

            UserRoutes.Routes(app);

            ProductRoutes.Routes(app);

        }
    }
}
