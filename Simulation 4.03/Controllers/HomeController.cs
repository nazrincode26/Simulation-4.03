using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Simulation_4._03.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

       
    }
}
