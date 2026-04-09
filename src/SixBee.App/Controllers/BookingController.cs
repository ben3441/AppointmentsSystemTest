using Microsoft.AspNetCore.Mvc;
using SixBee.App.Models;
using SixBee.App.Services;
using SixBee.App.Utilities;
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
        return View(new AppointmentFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AppointmentFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var appointment = new Appointment
        {
            PatientName = model.PatientName,
            AppointmentDateTime = ClinicTime.ToUtcDateTimeOffset(model.AppointmentDateTime!.Value),
            Description = model.Description,
            ContactNumber = model.ContactNumber,
            EmailAddress = model.EmailAddress
        };

        await _appointmentService.CreateAsync(appointment);
        return RedirectToAction(nameof(Success));
    }

    public IActionResult Success()
    {
        return View();
    }
}
