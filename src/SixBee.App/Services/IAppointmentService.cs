using SixBee.App.Models;
using SixBee.App.ViewModels;

namespace SixBee.App.Services;

public interface IAppointmentService
{
    Task<Appointment> CreateAsync(BookingFormViewModel model);
}
