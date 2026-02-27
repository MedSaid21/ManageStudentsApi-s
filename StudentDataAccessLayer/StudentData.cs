using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;

namespace StudentDataAccessLayer
{
    public class StudentDTO
    {
        public int Id {  get; set; }
        public string Name { get; set; }

        public int Age { get; set; }

        public int Grade { get; set; }

        public StudentDTO(int id, string name, int age, int grade)
        {
            Id = id;
            Name = name;
            Age = age;
            Grade = grade;
        }
    }
    public class StudentData
    {
        static string _connectionString = "Server=localhost;Database=StudentsDB;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static List<StudentDTO> GetAllStudents()
        {
            List<StudentDTO> students = new List<StudentDTO>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllStudents", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(
                                    new StudentDTO(
                                        reader.GetInt32(reader.GetOrdinal("Id")),
                                        reader.GetString(reader.GetOrdinal("Name")),
                                        reader.GetInt32(reader.GetOrdinal("Age")),
                                        reader.GetInt32(reader.GetOrdinal("Grade"))
                                        )
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                }
            }

            return students;
        }

        public static List<StudentDTO> GetPassedStudents()
        {
            List<StudentDTO> passedSudents = new List<StudentDTO>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPassedStudents", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                passedSudents.Add(
                                    new StudentDTO(
                                        reader.GetInt32(reader.GetOrdinal("Id")),
                                        reader.GetString(reader.GetOrdinal("Name")),
                                        reader.GetInt32(reader.GetOrdinal("Age")),
                                        reader.GetInt32(reader.GetOrdinal("Grade"))
                                        ));
                            }
                        }
                    }
                    catch (Exception ex) { }
                }
            }

            return passedSudents;
        }

        public static int GetAverageGrades()
        {
            int avg = 0;
            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                using(SqlCommand command = new SqlCommand("SP_GetAvrageGrades", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();  
                        object result = command.ExecuteScalar();

                        if (result != DBNull.Value && int.TryParse(result.ToString(), out int average))
                        {
                            avg = average;
                        }
                    }
                    catch(Exception ex)
                    { }   
                }
            }

            return avg; 
        }

        public static StudentDTO GetStudentByID(int id)
        {
            StudentDTO student = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_GetStudentByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@StudentID", SqlDbType.Int).Value = id;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            student = new StudentDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetInt32(reader.GetOrdinal("Age")),
                                reader.GetInt32(reader.GetOrdinal("Grade"))
                            );
                        }
                    }
                }catch(Exception ex) { }
              
            }

            return student;
        }




        public static int AddNewStudent(StudentDTO student)

        {
            int StudentID = -1;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddStudent", connection))
                {
                    
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter Nameparam = new SqlParameter("@Name", DbType.String);
                    Nameparam.Value = student.Name;
                    command.Parameters.Add(Nameparam);


                    SqlParameter Ageparam = new SqlParameter("@Age", DbType.Int32);
                    Ageparam.Value = student.Age;
                    command.Parameters.Add(Ageparam);

                    SqlParameter Gradeparam = new SqlParameter("@Grade", DbType.Int32);
                    Gradeparam.Value = student.Age;
                    command.Parameters.Add(Gradeparam);



                    SqlParameter param = new SqlParameter("@NewID",DbType.Int32);
                    command.Parameters.Add(param).Direction = ParameterDirection.Output;
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        StudentID = (int)command.Parameters["@NewID"].Value;
                    }
                    catch (Exception ex) { }

                }
            }

            return StudentID;
        }


        public static bool UpdateStudent(StudentDTO SDTO )
        {
            int RowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = SDTO.Id;
                    command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = SDTO.Name;
                    command.Parameters.Add("@Age", SqlDbType.Int).Value = SDTO.Age;
                    command.Parameters.Add("@Grade", SqlDbType.Int).Value = SDTO.Grade;

                    try
                    {
                        connection.Open(); 
                        RowsAffected = command.ExecuteNonQuery();
                    }catch (Exception ex) { }

                }
            }
            return RowsAffected > 0;
        }


        public static bool DeleteStudent(int id)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@StudentID",SqlDbType.Int).Value = id;

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }catch(Exception ex) { }
                }
            }

            return rowsAffected > 0;
        }


    }
}
