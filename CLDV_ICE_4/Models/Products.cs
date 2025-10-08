using System.ComponentModel.DataAnnotations;

namespace CLDV_ICE_4.Models
{
    public class Products
    {
        [Key]
        public int product_id { get; set; }

        public string name { get; set; }

        public string description { get; set; }

        public decimal price { get; set; }

        public int stock_quantity { get; set; }

        public string image_url { get; set; }

        public DateTime created_at { get; set; }
               
    }
}
