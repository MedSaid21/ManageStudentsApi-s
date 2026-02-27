using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentBuissnessLayer;
using StudentDataAccessLayer;
namespace StudentAPI.Controllers
{
    [Route("api/Students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpGet("All",Name ="GetAllStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<IEnumerable<StudentDTO>> GetAllStudents()
        {
            List<StudentDTO> students = StudentBuissnessLayer.Student.GetAllStudents();
            if (students.Count == 0)
            {
                return NotFound("Students NOT found !");
            }
            return Ok(students);
        }


        [HttpGet("Passed", Name = "GetPassedStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentDTO>> GetPassedStudents()
        {
            List<StudentDTO> passedStudents = StudentBuissnessLayer.Student.GetPassedStudents();
            if (passedStudents.Count == 0)
            {
                return NotFound("No student found . ");
            }
            return Ok(passedStudents);
        }



        [HttpGet("Avg", Name = "GetAverage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<double> GetAverageGrades()
        {
            
            double avg =StudentBuissnessLayer.Student.GetAverageGrades();

            return Ok(avg);
        }

        [HttpGet("{id}", Name = "GetStudentByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<StudentDTO> GetStudentByID(int id)
        {
            if (id < 0)
                return BadRequest($"this {id} isn't accepted !");
            
            StudentBuissnessLayer.Student student = StudentBuissnessLayer.Student.Find(id) ;


            if (student == null)
            {
                return NotFound("Not found student");
            }

            StudentDTO studentDTO = student.SDTO;

            return Ok(studentDTO);
        }

        [HttpPost("AddNew", Name = "AddStudent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult AddStudent(StudentDTO SDTO)
        {
           if(SDTO == null || string.IsNullOrEmpty(SDTO.Name) || SDTO.Age<0 || SDTO.Grade<0)
                return BadRequest("Invalid student data !");

            Student student = new Student(SDTO);
            student.Save();

            SDTO.Id = student.Id;

           return CreatedAtRoute("GetStudentByID", new { id = SDTO.Id }, SDTO);
          
        }


        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult<StudentDTO> UpdateStudent(int id, StudentDTO SDTO )
        {
            if (id < 0 || SDTO == null || string.IsNullOrEmpty(SDTO.Name) || SDTO.Age < 0 || SDTO.Grade < 0)
            {
                return BadRequest("Invalid student data");
            }
            Student student = Student.Find(id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            student.Name = SDTO.Name;
            student.Age =  SDTO.Age;
            student.Grade = SDTO.Grade;

            if(student.Save())
            {
                return Ok(SDTO);
            }
            else
            {
                return StatusCode(500, new { message = "Error updating student !" });
            }

        }




        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid id ");
            }

            Student student = Student.Find(id);
            if (student == null)
            {
                return NotFound("Student not found !");
            }

            if(Student.Delete(id))
            {
                return Ok($"studet with id : {id} remved ");

            }
            else
            {
                return StatusCode(500, new { message = "Error Deleting student !" });
            }
        }



    }
}
