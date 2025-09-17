using Microsoft.AspNetCore.Mvc;

namespace TestTask2.Controllers
{
    public class ExcelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetFile() { 
            


            return View();
        
        }
        
    }
}
