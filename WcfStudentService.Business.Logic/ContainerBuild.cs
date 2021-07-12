using Autofac;
using WcfStudentService.Infrastructure.Repositories;

namespace WcfStudentService.Business.Logic
{
    public class ContainerBuild
    {
        public static IContainer Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<StudentService>().As<IStudentService>();
            builder.RegisterType<StudentRepository>().As<IStudentRepository>();

            var container = builder.Build();
            return container;
        }
    }
}