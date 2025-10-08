using System.ComponentModel.DataAnnotations;

namespace CLDV_ICE_4.Models
{
    public class Orders
    {
        [Key]
        public int order_id { get; set; }

        public int customer_id { get; set; }

        public DateTime order_date { get; set; }

        public decimal total_amount { get; set; }

        public string status { get; set; }

        public Customers Customer { get; set; }
    }
}
