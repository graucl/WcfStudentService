using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using WcfStudentService.Common.Models;

namespace WcfStudentService.Business.Logic
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IStudentService
    {
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Student",
            ResponseFormat = WebMessageFormat.Json)]
        int AddStudent(Student student);

        [OperationContract]
        int GetAge(DateTime birthday);
    }
}
