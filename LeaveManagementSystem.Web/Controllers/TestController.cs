using Microsoft.AspNetCore.Mvc;
using LeaveManagementSystem.Web.Models; 

namespace LeaveManagementSystem.Web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new Models.TestViewModel
            {
                Name = "John Doe",
                Age = 30,
                Email = "johndoe@example.com",  
                //DateOfBirth = new DateTime(1993, 12, 01)
            };
            return View(data);
        }
    }
}
