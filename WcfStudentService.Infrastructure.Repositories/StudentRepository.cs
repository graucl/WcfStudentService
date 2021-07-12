using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WcfStudentService.Common.Models;

namespace WcfStudentService.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        public static string _connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        public int Add(Student student)
        {
            var result = -1;
            var queryString = string.Format("INSERT INTO Students VALUES ({0}, '{1}', '{2}', '{3}', {4})",
                                            student.StudentId, student.Name, student.Surname, student.Birthday.ToString("yyyy-MM-dd"), student.Age);
            using (SqlConnection connection = new SqlConnection(
               _connectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                command.Connection.Open();
                result = command.ExecuteNonQuery();
            }

            return result;
        }
    }
}
