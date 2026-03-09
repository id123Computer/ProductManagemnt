using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class CProduct
    {
        [Key]
        public int ProductID { get; set; }
        [DisplayName("Product Name")]

        public string? ProductName { get; set; }
        public int Price { get; set; }
    }
}
