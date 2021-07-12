using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using WcfStudentService.Common.Models;

namespace WcfStudentService.Business.Logic
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IStudentService
    {
        [OperationContract]
        int AddStudent(Student student);

        [OperationContract]
        int GetAge(DateTime birthday);
    }
}
