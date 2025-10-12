using System.ComponentModel.DataAnnotations;

namespace CLDV_ICE_4.Models
{
    public class Customers
    {
        [Key]
        public int customer_id { get; set; }

        public string first_name { get; set; }

        public string last_name { get; set; }

        public string email { get; set; }

        public string address { get; set; }

        public string city { get; set; }

        public string postal_code { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;

        public ICollection<Orders>? Orders { get; set; }
    }
}
