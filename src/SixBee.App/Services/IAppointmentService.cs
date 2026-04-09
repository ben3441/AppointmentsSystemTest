using SixBee.App.Models;
using SixBee.App.ViewModels;

namespace SixBee.App.Services;

public interface IAppointmentService
{
    Task<Appointment> CreateAsync(BookingFormViewModel model);
    Task<List<Appointment>> GetAllOrderedByDateAsync();
    Task<Appointment?> GetByIdAsync(int id);
    Task<bool> ApproveAsync(int id);
    Task<bool> UpdateAsync(AppointmentEditViewModel model);
    Task<bool> DeleteAsync(int id);
}
