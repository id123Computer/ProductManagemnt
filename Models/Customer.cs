using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        [DisplayName("Customer Name")]

        public string? Name { get; set; }
        public int Age { get; set; }
        public int MobileNo { get; set; }
    }
}
