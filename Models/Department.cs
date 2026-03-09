using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }
        [Required, StringLength(50)]
        [DisplayName("Department Name")]

        public string DepartmentName { get; set; }
    }
}
