using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem_MiniProject.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles ="Patient")]
    public class BillingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
