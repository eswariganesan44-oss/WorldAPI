using System.ComponentModel.DataAnnotations;

namespace WorldAPI.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string DepartmentName { get; set; }
        public string EmailId { get; set; } 
        public DateOnly DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
    }
}
