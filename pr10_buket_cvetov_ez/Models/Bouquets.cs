using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace pr10_buket_cvetov_ez.Models
{
    public partial class Bouquets
    {
        public Bouquets()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public decimal Price { get; set; }

        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
