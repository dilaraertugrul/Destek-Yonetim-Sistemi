using Microsoft.AspNetCore.Mvc;

namespace ProjectBasics.Controllers{
    public class HomeController : Controller{
        public IActionResult Index(){
            return View();
        }
        public IActionResult Privacy(){
            return View();
        }
    }
}
