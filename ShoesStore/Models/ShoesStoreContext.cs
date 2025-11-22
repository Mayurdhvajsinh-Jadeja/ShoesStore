using ShoesStore.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ShoesStore.Data
{
    public class ShoesStoreContext : DbContext
    {
        public ShoesStoreContext() : base("name=ShoesStoreContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
    }

}