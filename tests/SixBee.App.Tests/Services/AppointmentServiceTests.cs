using Microsoft.EntityFrameworkCore;
using SixBee.App.Data;
using SixBee.App.Models;
using SixBee.App.Services;
using SixBee.App.Utilities;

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

    private static Appointment MakeAppointment(string name = "Test Patient", int daysFromNow = 7)
    {
        return new Appointment
        {
            PatientName = name,
            AppointmentDateTime = DateTimeOffset.UtcNow.AddDays(daysFromNow),
            Description = "Test appointment",
            ContactNumber = "07700900000",
            EmailAddress = "test@example.com"
        };
    }

    [Fact]
    public async Task CreateAsync_SavesAppointmentWithPendingStatus()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var result = await service.CreateAsync(MakeAppointment("John Smith"));

        Assert.Equal(AppointmentStatus.Pending, result.Status);
        Assert.Equal("John Smith", result.PatientName);
        Assert.Single(db.Appointments);
    }

    [Fact]
    public async Task CreateAsync_SetsTimestamps()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var result = await service.CreateAsync(MakeAppointment("Jane Doe", 3));

        Assert.NotEqual(default, result.CreatedAt);
        Assert.NotEqual(default, result.UpdatedAt);
    }

    [Fact]
    public async Task GetAllOrderedByDateAsync_ReturnsInDateOrder()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        await service.CreateAsync(MakeAppointment("Later", 10));
        await service.CreateAsync(MakeAppointment("Earlier", 2));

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

        var appointment = await service.CreateAsync(MakeAppointment());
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

        var appointment = await service.CreateAsync(MakeAppointment("To Delete", 1));
        var result = await service.DeleteAsync(appointment.Id);

        Assert.True(result);
        Assert.Empty(db.Appointments);
    }

    [Fact]
    public async Task CreateAsync_PreservesUtcAppointmentDateTimeOffset()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var appointment = MakeAppointment();
        appointment.AppointmentDateTime = ClinicTime.ToUtcDateTimeOffset(new DateTime(2030, 6, 15, 10, 0, 0));

        var result = await service.CreateAsync(appointment);

        Assert.Equal(TimeSpan.Zero, result.AppointmentDateTime.Offset);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesAppointmentFields()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var appointment = await service.CreateAsync(MakeAppointment("Original Name"));

        var updated = new Appointment
        {
            Id = appointment.Id,
            PatientName = "Updated Name",
            AppointmentDateTime = DateTimeOffset.UtcNow.AddDays(10),
            Description = "Updated description",
            ContactNumber = "07700900007",
            EmailAddress = "updated@example.com"
        };

        var result = await service.UpdateAsync(updated);

        Assert.True(result);
        var fetched = await service.GetByIdAsync(appointment.Id);
        Assert.Equal("Updated Name", fetched!.PatientName);
        Assert.Equal("Updated description", fetched.Description);
    }

    [Fact]
    public async Task UpdateAsync_SetsUpdatedAtTimestamp()
    {
        using var db = CreateDbContext();
        var service = new AppointmentService(db);

        var appointment = await service.CreateAsync(MakeAppointment());
        var originalUpdatedAt = appointment.UpdatedAt;

        var updated = new Appointment
        {
            Id = appointment.Id,
            PatientName = "Changed",
            AppointmentDateTime = appointment.AppointmentDateTime,
            Description = appointment.Description,
            ContactNumber = appointment.ContactNumber,
            EmailAddress = appointment.EmailAddress
        };

        await service.UpdateAsync(updated);

        var fetched = await service.GetByIdAsync(appointment.Id);
        Assert.True(fetched!.UpdatedAt >= originalUpdatedAt);
    }
}
