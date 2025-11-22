namespace ShoesStore.Migrations
{
    using ShoesStore.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ShoesStore.Data.ShoesStoreContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ShoesStore.Data.ShoesStoreContext context)
        {
            context.Users.AddOrUpdate(u => u.Username,
         new User { Username = "admin", Password = "admin123" },
         new User { Username = "john", Password = "john123" }
     );

            // Seed Products
            context.Products.AddOrUpdate(p => p.Name,
                new Product { Name = "Nike Air Max 270", Price = 129.99M, ImageUrl = "/Content/Images/airmax270.jpg" },
                new Product { Name = "Nike Air Force 1", Price = 109.99M, ImageUrl = "/Content/Images/airforce1.jpg" },
                new Product { Name = "Nike Dunk Low", Price = 119.99M, ImageUrl = "/Content/Images/dunklow.jpg" },
                new Product { Name = "Nike Pegasus Trail", Price = 139.99M, ImageUrl = "/Content/Images/pegasus.jpg" },
                new Product { Name = "Nike Blazer Mid", Price = 99.99M, ImageUrl = "/Content/Images/blazer.jpg" }
            );
        }
    }
}
