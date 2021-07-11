using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace WcfStudentService
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        int AddStudent(CompositeType composite);
    }

    [DataContract]
    public class CompositeType
    {
        int studentId = -1;
        string name = string.Empty;
        string surname = string.Empty;
        DateTime birthday = new DateTime();
        int age = 0;

        [DataMember]
        public int StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        [DataMember]
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        [DataMember]
        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        [DataMember]
        public DateTime Birthday
        {
            get { return birthday; }
            set { birthday = value; }
        }

        [DataMember]
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
    }
}
