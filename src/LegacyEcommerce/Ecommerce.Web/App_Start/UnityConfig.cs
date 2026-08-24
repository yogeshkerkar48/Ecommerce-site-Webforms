using Ecommerce.Core.Interfaces;
using Ecommerce.Data.Repositories;
using Ecommerce.Services;
using Unity;

namespace Ecommerce.Web
{
    // Web Forms has no built-in dependency resolver (unlike MVC's DependencyResolver).
    // We build the Unity container once at startup and expose it statically so a
    // shared BasePage can resolve services for each .aspx page / user control.
    public static class UnityConfig
    {
        public static IUnityContainer Container { get; private set; }

        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterType<IProductRepository, ProductRepository>();
            container.RegisterType<ICategoryRepository, CategoryRepository>();
            container.RegisterType<IProductService, ProductService>();
            container.RegisterType<ICategoryService, CategoryService>();
            container.RegisterType<ICartService, CartService>();
            container.RegisterType<IOrderRepository, OrderRepository>();
            container.RegisterType<ICheckoutService, CheckoutService>();
            container.RegisterType<IOrderService, OrderService>();

            Container = container;
        }
    }
}
