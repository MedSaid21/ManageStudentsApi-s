using StudentDataAccessLayer;

namespace StudentBuissnessLayer
{
    public class Student
    {
        public enum Mode { AddNew , Update}
        public Mode mode = Mode.AddNew;
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }

        public StudentDTO SDTO { get
            {
                return new StudentDTO(this.Id,this.Name,this.Age,this.Grade);
            } }
        public Student(StudentDTO studentDTO,Mode cMode = Mode.AddNew)
        {
            this.Id = studentDTO.Id;
            this.Name = studentDTO.Name;
            this.Age = studentDTO.Age;
            this.Grade = studentDTO.Grade;
             mode = cMode;
        }
        public static List<StudentDTO>  GetAllStudents()
        {
            return StudentData.GetAllStudents();
        }

        public static List<StudentDTO> GetPassedStudents()
        {
            return StudentData.GetPassedStudents();
        }

        public static int GetAverageGrades()
        {
            return StudentData.GetAverageGrades();
        }

        public static Student Find(int id)
        {

            StudentDTO studentDTO = StudentData.GetStudentByID(id); 
            if(studentDTO != null)
            {
                return new Student(studentDTO, Mode.Update);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNew()
        {
           
            this.Id = StudentData.AddNewStudent(this.SDTO);

            return this.Id != -1;
        }

        private bool _UpdateStudent()
        {
            return StudentData.UpdateStudent(SDTO);
        }

        public bool Save()
        {

            switch(mode)
            {
                case Mode.AddNew:
                    if (_AddNew())
                    {
                        mode = Mode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case Mode.Update:
                    return _UpdateStudent();
            }

           return false;
          
        }

        public static bool Delete(int id)
        {
            return StudentData.DeleteStudent(id);
        }


    }
}
