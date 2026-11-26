using GymMangement.Contexts;
using GymMangement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    public class PlanController : Controller
    {

        public async Task<IActionResult> Index()
        {
            using GymDBContext context = new GymDBContext();
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }

       
    }
}
