using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixBee.App.Models;
using SixBee.App.Services;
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

        var model = new AppointmentEditViewModel
        {
            Id = appointment.Id,
            PatientName = appointment.PatientName,
            AppointmentDateTime = appointment.AppointmentDateTime,
            Description = appointment.Description,
            ContactNumber = appointment.ContactNumber,
            EmailAddress = appointment.EmailAddress
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AppointmentEditViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var appointment = new Appointment
        {
            Id = model.Id,
            PatientName = model.PatientName,
            AppointmentDateTime = model.AppointmentDateTime!.Value,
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
