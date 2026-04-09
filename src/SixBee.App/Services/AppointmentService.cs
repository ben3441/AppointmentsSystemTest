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
}
