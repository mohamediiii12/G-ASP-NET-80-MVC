using Microsoft.AspNetCore.Mvc;
using G_ASP_NET_80_MVC.Contexts;
using Microsoft.EntityFrameworkCore;
using G_ASP_NET_80_MVC.Repositories;
using G_ASP_NET_80_MVC.IRepository;
using G_ASP_NET_80_MVC.Entities;
namespace G_ASP_NET_80_MVC.Controllers
{
    public class PlanController : Controller
    {
        //private readonly GymDbContext dbContext = new GymDbContext();
        //private readonly PlanRepository planRepository = new PlanRepository();
        //private readonly IPlanRepository planRepository = new PlanRepository();
        public IPlanRepository _planRepository;
        public IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepository _planRepository, IMembershipRepository membershipRepository)
        {
            this._planRepository = _planRepository;
            this._membershipRepository = membershipRepository; 
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planRepository.GetAllPlansAsync(cancellationToken);
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan == null||!plan.IsActive)
            {
                TempData["ErrorMessage"] ="Cannot edit this plan because it is not active or does not exist.";
                return RedirectToAction(nameof(Index));
            }

            var activeMembershipPlans = await _membershipRepository.AnyAsync(x=>x.PlanId==id && x.EndDate>DateTime.Now, cancellationToken);
            if (activeMembershipPlans)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan because there are active memberships associated with it.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,Plan updatedPlan,CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Errors count: " + ModelState.ErrorCount);
                return View(updatedPlan);
            }
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan because it is not active or does not exist.";
                return RedirectToAction(nameof(Index));
            }

            var activeMembershipPlans = await _membershipRepository.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, cancellationToken);
            if (activeMembershipPlans)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan because there are active memberships associated with it.";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(cancellationToken);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update the plan.";
                return View(updatedPlan);
            }

        }
    }
}
