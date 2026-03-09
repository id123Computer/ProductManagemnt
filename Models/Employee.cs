using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Models
{
    public class Employee
    {
        [Key]
        public int Emp_ID { get; set; }
        [Required, StringLength(200)]
        [DisplayName("Name")]
        public string Emp_Name { get; set; }
        [Required, Range(18,65)]
        [DisplayName("Age")]

        public int Emp_age { get; set; }
        [Required]
        [DisplayName("Gender")]

        public string Emp_Gender { get; set; }
        [Required,StringLength(15)]
        [DisplayName("Mobile")]

        public string Emp_Mobile { get; set; }
        [Required]
        [DisplayName("Salary")]

        public int Emp_Salary { get; set; }
        [DisplayName("Status")]

        public bool Emp_status { get; set; }

        [ForeignKey("Department")]
        [Required(ErrorMessage ="Please Select a Department.")]
        public int Dept_Id { get; set; }

        public Department? Department { get; set; }

    }
}
