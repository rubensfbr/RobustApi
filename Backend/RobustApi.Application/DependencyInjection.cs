using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RobustApi.Application.Usecases.Product.Add;
using RobustApi.Application.Usecases.Product.Delete;
using RobustApi.Application.Usecases.Product.GetById;
using RobustApi.Application.Usecases.Product.GetList;
using RobustApi.Application.Usecases.Product.Update;
using RobustApi.Application.Usecases.User.ListUsers;
using RobustApi.Application.Usecases.User.Login;
using RobustApi.Application.Usecases.User.Register;
using RobustApi.Application.Usecases.User.Update;

namespace RobustApi.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            AddUsecases(services);

            AddFluentValidator(services);

            return services;

        }
        private static void AddUsecases(IServiceCollection services)
        {
            // Registramos cada Use Case individualmente
            services.AddScoped<RegisterUserUsecase>();
            services.AddScoped<LoginUserUseCase>();
            services.AddScoped<ListUsersUseCase>();
            services.AddScoped<AddProductUsercase>();
            services.AddScoped<GetProductListUsecase>();
            services.AddScoped<GetByIdProductUsecase>();
            services.AddScoped<UpdateUserUsecase>();
            services.AddScoped<DeleteProductUsecase>();
            services.AddScoped<UpdateProductUsecase>();
        }

        private static void AddFluentValidator(IServiceCollection services)
        {
            // Varre o assembly atual em busca de classes que herdam de AbstractValidator
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

           }



    }
}