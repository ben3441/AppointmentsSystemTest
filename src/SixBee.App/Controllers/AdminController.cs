using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixBee.App.Models;
using SixBee.App.Services;
using SixBee.App.Utilities;
using SixBee.App.ViewModels;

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

    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment is null)
            return NotFound();

        var model = new AppointmentFormViewModel
        {
            Id = appointment.Id,
            PatientName = appointment.PatientName,
            AppointmentDateTime = ClinicTime.ToLocalDateTime(appointment.AppointmentDateTime),
            Description = appointment.Description,
            ContactNumber = appointment.ContactNumber,
            EmailAddress = appointment.EmailAddress
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AppointmentFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (!model.Id.HasValue)
            return BadRequest();

        var appointment = new Appointment
        {
            Id = model.Id.Value,
            PatientName = model.PatientName,
            AppointmentDateTime = ClinicTime.ToUtcDateTimeOffset(model.AppointmentDateTime!.Value),
            Description = model.Description,
            ContactNumber = model.ContactNumber,
            EmailAddress = model.EmailAddress
        };

        var success = await _appointmentService.UpdateAsync(appointment);
        if (!success)
            return NotFound();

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
