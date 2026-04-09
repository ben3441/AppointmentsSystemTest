using Microsoft.EntityFrameworkCore;
using SixBee.App.Data;
using SixBee.App.Models;
using SixBee.App.ViewModels;

namespace SixBee.App.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _db;

    public AppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Appointment> CreateAsync(BookingFormViewModel model)
    {
        var appointment = new Appointment
        {
            PatientName = model.PatientName,
            AppointmentDateTime = model.AppointmentDateTime!.Value,
            Description = model.Description,
            ContactNumber = model.ContactNumber,
            EmailAddress = model.EmailAddress,
            Status = AppointmentStatus.Pending
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return appointment;
    }

    public async Task<List<Appointment>> GetAllOrderedByDateAsync()
    {
        return await _db.Appointments
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _db.Appointments.FindAsync(id);
    }

    public async Task<bool> ApproveAsync(int id)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment is null)
            return false;

        appointment.Status = AppointmentStatus.Approved;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(AppointmentEditViewModel model)
    {
        var appointment = await _db.Appointments.FindAsync(model.Id);
        if (appointment is null)
            return false;

        appointment.PatientName = model.PatientName;
        appointment.AppointmentDateTime = model.AppointmentDateTime!.Value;
        appointment.Description = model.Description;
        appointment.ContactNumber = model.ContactNumber;
        appointment.EmailAddress = model.EmailAddress;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment is null)
            return false;

        _db.Appointments.Remove(appointment);
        await _db.SaveChangesAsync();
        return true;
    }
}
