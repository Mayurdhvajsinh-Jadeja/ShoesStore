using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoesStore.Models
{
    public class User
    {
        public int UserId { get; set; }   // PK
        public string Username { get; set; }
        public string Password { get; set; }
    }
}