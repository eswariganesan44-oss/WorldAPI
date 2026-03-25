using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorldAPI.Data;
using WorldAPI.DTO.Country;
using WorldAPI.DTO.Student;
using WorldAPI.Model;

namespace WorldAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public StudentController(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<IEnumerable<GetStudentDto>> GetAll()
        {
            var student = _dbContext.StudentList.ToList();
            var student_list = _mapper.Map<List<GetStudentDto>>(student);

            //if (student_list == null)
            if (!student_list.Any())
            {
                return NoContent();
            }
            return Ok(student_list);

        }

        [HttpPost]
        public ActionResult<CreateStudentDto> Create([FromBody] CreateStudentDto student)
        {
            var result = _dbContext.StudentList.AsQueryable().Where(x => x.Name.ToLower().Trim() == student.Name.ToLower().Trim()).Any();
            if (result)
            {
                return Conflict("Student already exists.");
            }

            // Country country = new Country();
            //country.Name= countryDto.Name;
            // country.ShortName= countryDto.ShortName;
            // country.CountryCode= countryDto.CountryCode;

            var studentList = _mapper.Map<Student>(student);




            _dbContext.StudentList.Add(studentList);
            _dbContext.SaveChanges();
            return CreatedAtAction("GetById", new { name = student.Name }, student);
        }

        //[HttpGet("{name:string}")]

        [HttpGet("by-name/{name}")]
        public ActionResult<GetStudentDto> GetById(string name)
        {
            var student = _dbContext.StudentList.FirstOrDefault(s => s.Name == name);

            if (student == null)
            {
                return NoContent();
            }
            var studentDto = _mapper.Map<GetStudentDto>(student);

            return Ok(studentDto);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Student> Update(int id, [FromBody] Student student)
        {
            if (student == null || id != student.Id)
            {
                return BadRequest();
            }
            var studentFromDb = _dbContext.StudentList.Find(id);
            if (studentFromDb == null)
            {
                return NotFound();
            }

            studentFromDb.Name = student.Name;
            studentFromDb.DepartmentName = student.DepartmentName;
            studentFromDb.EmailId = student.EmailId;
            studentFromDb.PhoneNumber = student.PhoneNumber;
            studentFromDb.DateOfBirth = student.DateOfBirth;
            //studentFromDb.CountryCode = student.CountryCode;

            _dbContext.StudentList.Update(studentFromDb);
            _dbContext.SaveChanges();
            return NoContent();
        }

    }
}
