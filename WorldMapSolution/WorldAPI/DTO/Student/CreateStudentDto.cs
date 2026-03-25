using System.ComponentModel.DataAnnotations;

namespace WorldAPI.DTO.Student
{
    public class CreateStudentDto
    {
        public string Name { get; set; }

        public string DepartmentName { get; set; }
        public string EmailId { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
    }
}
