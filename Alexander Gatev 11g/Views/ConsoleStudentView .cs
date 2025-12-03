using Izpitvane.Controllers;
using Izpitvane.Services;

namespace Izpitvane
{
    public class ConsoleStudentView
    {
        static void Main(string[] args)
        {
            StudentService service = new StudentService();
            ConsoleStudentView view = new ConsoleStudentView();
            StudentController controller = new StudentController(service, view);

            controller.Run();
        }

    }
}
