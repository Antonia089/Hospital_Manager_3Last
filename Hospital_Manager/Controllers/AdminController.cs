using Hospital_Manager.Core.Interfaces;
using Hospital_Manager.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Manager.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }


        public async Task<IActionResult> PendingDoctors()
        {
            var doctors = await _adminService.GetPendingDoctorsAsync();
            return View(doctors);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptDoctor(int id)
        {
            var result = await _adminService.AcceptDoctorAsync(id);
            if (result == null) return NotFound();
            return RedirectToAction("PendingDoctors");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> RejectDoctor(int id)
        {
            var result = await _adminService.RejectDoctorAsync(id);
            if (result == null) return NotFound();
            return RedirectToAction("PendingDoctors");
        }
    }
}
