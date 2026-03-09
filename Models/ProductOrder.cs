using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Models
{
    public class ProductOrder
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Products")]
        [DisplayName("Product ID")]
        public int ProductID { get; set; }
        public Product? Products { get; set; }
        [ForeignKey("No of Orders")]
        [DisplayName("Orders")]

        public int OrderID { get; set; }
        public Order? Orders { get; set; }
    }
}
