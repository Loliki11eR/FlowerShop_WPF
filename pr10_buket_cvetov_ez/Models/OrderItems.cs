using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace pr10_buket_cvetov_ez.Models
{
    public partial class OrderItems
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public int Bouquet { get; set; }

        public virtual Bouquets BouquetNavigation { get; set; }
        public virtual Orders OrderNavigation { get; set; }
    }
}
