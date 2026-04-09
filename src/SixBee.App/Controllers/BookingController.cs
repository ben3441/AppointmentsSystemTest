using Microsoft.AspNetCore.Mvc;
using SixBee.App.Services;
using SixBee.App.ViewModels;

namespace SixBee.App.Controllers;

public class BookingController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public BookingController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    public IActionResult Index()
    {
        return View(new BookingFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(BookingFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _appointmentService.CreateAsync(model);
        return RedirectToAction(nameof(Success));
    }

    public IActionResult Success()
    {
        return View();
    }
}
