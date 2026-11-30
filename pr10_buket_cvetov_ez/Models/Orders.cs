using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace pr10_buket_cvetov_ez.Models
{
    public partial class Orders
    {
        public Orders()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        public int Id { get; set; }
        public int User { get; set; }
        public string DeliveryTime { get; set; }
        public string DeliveryAddress { get; set; }
        public decimal Cost { get; set; }

        public virtual Users UserNavigation { get; set; }
        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
