using Microsoft.AspNetCore.Mvc;
using G_ASP_NET_80_MVC.Contexts;
using Microsoft.EntityFrameworkCore;
using G_ASP_NET_80_MVC.Repositories;
using G_ASP_NET_80_MVC.IRepository;
namespace G_ASP_NET_80_MVC.Controllers
{
    public class PlanController : Controller
    {
        //private readonly GymDbContext dbContext = new GymDbContext();
        //private readonly PlanRepository planRepository = new PlanRepository();
        //private readonly IPlanRepository planRepository = new PlanRepository();
        public IPlanRepository _planRepository;
        public PlanController(IPlanRepository _planRepository)
        {
            this._planRepository = _planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planRepository.GetAllPlansAsync(cancellationToken);
            return View(plans);
        }
    }
}
