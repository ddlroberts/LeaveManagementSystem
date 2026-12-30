using LeaveManagementSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LeaveManagementSystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Pricing()
        {
            var model = new PricingPageViewModel(
            [
                new PricingPlanViewModel(
                    "Starter",
                    "The essentials for a small team getting organized.",
                    "Free",
                    "",
                    [
                        "Up to 10 employees",
                        "Leave requests and balance tracking",
                        "One-step approvals",
                        "Request history"
                    ],
                    CanSelfRegister: true),
                new PricingPlanViewModel(
                    "Team",
                    "A smoother time-off workflow for growing teams.",
                    "$4",
                    "per employee / month",
                    [
                        "Everything in Starter",
                        "Unlimited employees",
                        "Custom leave types and allowances",
                        "Email request notifications",
                        "Team leave calendar"
                    ],
                    IsFeatured: true),
                new PricingPlanViewModel(
                    "Business",
                    "More visibility and control for larger organizations.",
                    "$8",
                    "per employee / month",
                    [
                        "Everything in Team",
                        "Multiple approval steps",
                        "Advanced leave reports",
                        "Priority support"
                    ])
            ]);

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}