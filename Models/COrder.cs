using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Models
{
    public class COrder
    {
        [Key]
        public int OrderID { get; set; }
        [ForeignKey("Customer")]
        public int CustomerID { get; set; }
        public Customer? Customer { get; set; }
        [ForeignKey("CProduct")]

        public int ProductID { get; set; }
        public CProduct CProduct { get; set; }
    }
}
