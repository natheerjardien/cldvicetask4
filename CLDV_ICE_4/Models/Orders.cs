using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLDV_ICE_4.Models
{
    public class Orders
    {
        [Key]
        public int order_id { get; set; }

        [ForeignKey("Customers")]
        public int customer_id { get; set; }

        public DateTime order_date { get; set; } = DateTime.Now;

        public decimal total_amount { get; set; }

        public string status { get; set; } = "Pending";

        [ForeignKey("customer_id")]
        public Customers? Customer { get; set; }

        public ICollection<Order_Items>? Order_Items { get; set; }
    }
}
