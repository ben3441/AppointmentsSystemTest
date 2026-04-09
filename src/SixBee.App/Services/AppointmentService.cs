using Microsoft.EntityFrameworkCore;
using SixBee.App.Data;
using SixBee.App.Models;

namespace SixBee.App.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _db;

    public AppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Appointment> CreateAsync(Appointment appointment)
    {
        var now = DateTimeOffset.UtcNow;

        appointment.Status = AppointmentStatus.Pending;
        appointment.CreatedAt = now;
        appointment.UpdatedAt = now;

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
        appointment.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(Appointment updated)
    {
        var appointment = await _db.Appointments.FindAsync(updated.Id);
        if (appointment is null)
            return false;

        appointment.PatientName = updated.PatientName;
        appointment.AppointmentDateTime = updated.AppointmentDateTime;
        appointment.Description = updated.Description;
        appointment.ContactNumber = updated.ContactNumber;
        appointment.EmailAddress = updated.EmailAddress;
        appointment.UpdatedAt = DateTimeOffset.UtcNow;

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
