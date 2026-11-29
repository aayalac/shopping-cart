using Microsoft.EntityFrameworkCore;
using ShoppingCart.Api.Shared.Domain.Entities;
using ShoppingCart.Api.Shared.Persistence;

namespace ShoppingCart.Api.Shared.Extensions;

public static class MigrationExtension
{

    public static async Task ApplyMigration(this IApplicationBuilder app)
    {
        using(var scope = app.ApplicationServices.CreateScope())
        {
            var service = scope.ServiceProvider;
            var loggerFactory = service.GetRequiredService<ILoggerFactory>();

            try
            {
                var context = service.GetRequiredService<ShoppingDbContext>();
                await context.Database.MigrateAsync();
                // agregar la logica para insertar la data master - data de prueba
                await SeedData(context);
            }
            catch(Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "Error en la migracion");

            }


        }
    }


    public static async Task SeedData(ShoppingDbContext context)
    {

        if(!context.Carts.Any())
        {
            var shoppingCart = CartBuilder
                                .CreateNew()
                                .SetCreatedOn(DateTime.UtcNow)
                                .SetCode("INIT_CODE")
                                .SetUserId("SYSTEM")
                                .AddItem(
                                    Item.CreateDefault("ITEM_CODE", "", 10, 15.00m, "Phone XX", "Moderno")
                                )
                                .AddItem(
                                    Item.CreateDefault("ITEM_AM", "", 10, 13.00m, "Macbook", "Potente")
                                )
                                .Build(Guid.NewGuid());

            context.Add(shoppingCart);

            var shoppingCartEmpty = CartBuilder
                                .CreateNew()
                                .SetCreatedOn(DateTime.UtcNow)
                                .SetCode("INIT_PASS")
                                .SetUserId("SYSTEM")
                                .Build(Guid.NewGuid());

            context.Add(shoppingCartEmpty);

            await context.SaveChangesAsync();
        }

    }

}