using System.ComponentModel.DataAnnotations;

namespace WorldAPI.DTO.Student
{
    public class GetStudentDto
    {
        public string Name { get; set; }
        public string DepartmentName { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
