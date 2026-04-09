using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixBee.App.Services;

namespace SixBee.App.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AdminController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    public async Task<IActionResult> Index()
    {
        var appointments = await _appointmentService.GetAllOrderedByDateAsync();
        return View(appointments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        await _appointmentService.ApproveAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _appointmentService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
