using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem_MiniProject.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = "Patient")]

    public class HomeController : Controller
    {
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(HomeController));
        public IActionResult Index()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Patient Home Index: " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        public IActionResult Aboutus()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Patient Home Aboutus: " + ex.Message);
                return NotFound(ex.Message);
            }
        }
    }
}
