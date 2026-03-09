using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class Order
    {
        [Key]
        //public int Id { get; set; }
        //public String? date { get; set; }
       // public int OrderNumber { get; set; }
        //public Product? Products { get; set; }

        public int OrderID { get; set; }
        public string OrderNumber { get; set; }
        public string Description { get; set; }
    }
}
