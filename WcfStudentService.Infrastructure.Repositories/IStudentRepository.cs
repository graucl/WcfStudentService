using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WcfStudentService.Common.Models;

namespace WcfStudentService.Infrastructure.Repositories
{
    public interface IStudentRepository
    {
        int Add(Student student);
    }
}
