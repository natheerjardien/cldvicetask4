using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLDV_ICE_4.Models
{
    public class Order_Items
    {
        [Key]
        public int order_item_id { get; set; }

        [ForeignKey("Orders")]
        public int order_id { get; set; }

        [ForeignKey("Products")]
        public int product_id { get; set; }

        public int quantity { get; set; }

        public decimal price_at_purchase { get; set; }

        public Orders? Orders { get; set; }

        public Products? Products { get; set; }
    }
}
