using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfStudentService
{
    public class Service1 : IService1
    {
        public static string _connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        public int AddStudent(CompositeType composite)
        {
            var result = -1;
            var queryString = string.Format("INSERT INTO Students VALUES ({0}, '{1}', '{2}', '{3}', {4})", 
                                            composite.StudentId, composite.Name, composite.Surname, composite.Birthday.ToString("yyyy-MM-dd"), composite.Age);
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
