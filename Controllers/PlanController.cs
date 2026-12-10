using Microsoft.AspNetCore.Mvc;
using G_ASP_NET_80_MVC.Contexts;
using Microsoft.EntityFrameworkCore;
namespace G_ASP_NET_80_MVC.Controllers
{
    public class PlanController : Controller
    {
     private readonly GymDbContext dbContext = new GymDbContext();
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
