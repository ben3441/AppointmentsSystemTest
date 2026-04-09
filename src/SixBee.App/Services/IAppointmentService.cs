using SixBee.App.Models;

namespace SixBee.App.Services;

public interface IAppointmentService
{
    Task<Appointment> CreateAsync(Appointment appointment);
    Task<List<Appointment>> GetAllOrderedByDateAsync();
    Task<Appointment?> GetByIdAsync(int id);
    Task<bool> ApproveAsync(int id);
    Task<bool> UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
}
