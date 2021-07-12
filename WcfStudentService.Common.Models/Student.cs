using System;
using System.Runtime.Serialization;

namespace WcfStudentService.Common.Models
{
    [DataContract]
    public class Student
    {
        [DataMember]
        public int StudentId { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Surname { get; set; }

        [DataMember]
        public DateTime Birthday { get; set; }

        [DataMember]
        public int Age { get; set; }
    }
}
