using KASHOP.BLL.Service;
using KASHOP.DAL.repository;
using KASHOP.DAL.Utils;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace KASHOP.PL
{
    public class AppConfigration
    {
        public static void Config(IServiceCollection services)
        {

            services.AddHttpContextAccessor();

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISeedData, RoleSeedData>();
            services.AddScoped<ISeedData, UserSeedData>();
            services.AddScoped<IAuthenticatinService, AuthenticatinService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICheckoutService, CheckoutService >();
            services.AddScoped<IOrderRepository,OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();

        }
    }
}
