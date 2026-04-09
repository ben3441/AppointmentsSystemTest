using Microsoft.EntityFrameworkCore;
using SixBee.App.Data;
using SixBee.App.Models;
using SixBee.App.Services;
using SixBee.App.ViewModels;

namespace SixBee.App.Tests.Services;

public class AppointmentServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_SavesAppointmentWithPendingStatus()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var model = new BookingFormViewModel
        {
            PatientName = "John Smith",
            AppointmentDateTime = DateTime.Now.AddDays(7),
            Description = "General checkup",
            ContactNumber = "07700900000",
            EmailAddress = "john@example.com"
        };

        var result = await service.CreateAsync(model);

        Assert.Equal(AppointmentStatus.Pending, result.Status);
        Assert.Equal("John Smith", result.PatientName);
        Assert.Single(db.Appointments);
    }

    [Fact]
    public async Task CreateAsync_SetsTimestamps()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var model = new BookingFormViewModel
        {
            PatientName = "Jane Doe",
            AppointmentDateTime = DateTime.Now.AddDays(3),
            Description = "Follow-up",
            ContactNumber = "07700900001",
            EmailAddress = "jane@example.com"
        };

        var result = await service.CreateAsync(model);

        Assert.NotEqual(default, result.CreatedAt);
        Assert.NotEqual(default, result.UpdatedAt);
    }

    [Fact]
    public async Task GetAllOrderedByDateAsync_ReturnsInDateOrder()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var later = new BookingFormViewModel
        {
            PatientName = "Later",
            AppointmentDateTime = DateTime.Now.AddDays(10),
            Description = "Later appointment",
            ContactNumber = "07700900002",
            EmailAddress = "later@example.com"
        };

        var earlier = new BookingFormViewModel
        {
            PatientName = "Earlier",
            AppointmentDateTime = DateTime.Now.AddDays(2),
            Description = "Earlier appointment",
            ContactNumber = "07700900003",
            EmailAddress = "earlier@example.com"
        };

        await service.CreateAsync(later);
        await service.CreateAsync(earlier);

        var results = await service.GetAllOrderedByDateAsync();

        Assert.Equal(2, results.Count);
        Assert.Equal("Earlier", results[0].PatientName);
        Assert.Equal("Later", results[1].PatientName);
    }

    [Fact]
    public async Task ApproveAsync_SetsStatusToApproved()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var model = new BookingFormViewModel
        {
            PatientName = "Test Patient",
            AppointmentDateTime = DateTime.Now.AddDays(5),
            Description = "Test",
            ContactNumber = "07700900004",
            EmailAddress = "test@example.com"
        };

        var appointment = await service.CreateAsync(model);
        var result = await service.ApproveAsync(appointment.Id);

        Assert.True(result);
        var updated = await service.GetByIdAsync(appointment.Id);
        Assert.Equal(AppointmentStatus.Approved, updated!.Status);
    }

    [Fact]
    public async Task ApproveAsync_ReturnsFalseForNonExistentId()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var result = await service.ApproveAsync(999);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAppointment()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var model = new BookingFormViewModel
        {
            PatientName = "To Delete",
            AppointmentDateTime = DateTime.Now.AddDays(1),
            Description = "Will be deleted",
            ContactNumber = "07700900005",
            EmailAddress = "delete@example.com"
        };

        var appointment = await service.CreateAsync(model);
        var result = await service.DeleteAsync(appointment.Id);

        Assert.True(result);
        Assert.Empty(db.Appointments);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesAppointmentFields()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var model = new BookingFormViewModel
        {
            PatientName = "Original Name",
            AppointmentDateTime = DateTime.Now.AddDays(5),
            Description = "Original",
            ContactNumber = "07700900006",
            EmailAddress = "original@example.com"
        };

        var appointment = await service.CreateAsync(model);

        var editModel = new AppointmentEditViewModel
        {
            Id = appointment.Id,
            PatientName = "Updated Name",
            AppointmentDateTime = DateTime.Now.AddDays(10),
            Description = "Updated description",
            ContactNumber = "07700900007",
            EmailAddress = "updated@example.com"
        };

        var result = await service.UpdateAsync(editModel);

        Assert.True(result);
        var updated = await service.GetByIdAsync(appointment.Id);
        Assert.Equal("Updated Name", updated!.PatientName);
        Assert.Equal("Updated description", updated.Description);
    }
}
