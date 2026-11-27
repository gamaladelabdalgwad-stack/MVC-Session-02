using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Session_02.Context;

namespace MVC_Session_02.Controllers
{
    public class PlansController : Controller
    {
    //    public IActionResult Test()
    //    {
    //        return View();
    //    }
    



        
        public IActionResult Index()
        {
            using GymDbContext context = new GymDbContext();

            var plans = context.Plans.AsNoTracking().ToList();

            return View(plans);


        }
    }
}
