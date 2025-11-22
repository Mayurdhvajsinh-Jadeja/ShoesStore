using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ShoesStore.Models
{
    public class CartItem
    {
        [Key]  // Only ONE primary key
        public int Id { get; set; }   // Identity column

        public int ProductId { get; set; }  // Just a foreign key, NOT identity

        public int Quantity { get; set; }

        // Navigation property
        public Product Product { get; set; }
    }

}
