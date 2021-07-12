using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WcfStudentService.Common.Models;
using WcfStudentService.Infrastructure.Repositories;

namespace WcfStudentService.Business.Logic
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository = new StudentRepository();
        public int AddStudent(Student student)
        {
            student.Age = GetAge(student.Birthday);
            var result = _studentRepository.Add(student);
            return result;
        }

        public int GetAge(DateTime birthday)
        {
            DateTime zeroTime = new DateTime(1, 1, 1);
            TimeSpan span = DateTime.Now - birthday;
            int age = (zeroTime + span).Year - 1;

            return age;
        }
    }
}
