using Microsoft.EntityFrameworkCore;

namespace CLDV_ICE_4.Models
{
    public class LemonTreeContext : DbContext
    {

        public LemonTreeContext(DbContextOptions<LemonTreeContext> options) : base(options) { }

        public DbSet<Products> products { get; set; }

        public DbSet<Customers> Customers { get; set; }

        public DbSet<Orders> Orders { get; set; }

        public DbSet<Order_Items> Order_Items { get; set; }
    }
}
