using System.ComponentModel.DataAnnotations;
using SixBee.App.Utilities;
using SixBee.App.ViewModels;

namespace SixBee.App.Tests.ViewModels;

public class AppointmentFormViewModelTests
{
    private static List<ValidationResult> Validate(AppointmentFormViewModel model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void NewAppointment_PastDate_FailsValidation()
    {
        var model = new AppointmentFormViewModel
        {
            PatientName = "Test",
            AppointmentDateTime = ClinicTime.NowLocal.AddDays(-1),
            Description = "Test",
            ContactNumber = "07700900000",
            EmailAddress = "test@example.com"
        };

        var results = Validate(model);
        Assert.Contains(results, r => r.MemberNames.Contains("AppointmentDateTime"));
    }

    [Fact]
    public void NewAppointment_FutureDate_PassesValidation()
    {
        var model = new AppointmentFormViewModel
        {
            PatientName = "Test",
            AppointmentDateTime = ClinicTime.NowLocal.AddDays(7),
            Description = "Test",
            ContactNumber = "07700900000",
            EmailAddress = "test@example.com"
        };

        var results = Validate(model);
        Assert.Empty(results);
    }

    [Fact]
    public void EditAppointment_PastDate_PassesValidation()
    {
        var model = new AppointmentFormViewModel
        {
            Id = 1,
            PatientName = "Test",
            AppointmentDateTime = ClinicTime.NowLocal.AddDays(-1),
            Description = "Test",
            ContactNumber = "07700900000",
            EmailAddress = "test@example.com"
        };

        var results = Validate(model);
        Assert.Empty(results);
    }

    [Fact]
    public void MissingRequiredFields_FailsValidation()
    {
        var model = new AppointmentFormViewModel();

        var results = Validate(model);
        Assert.NotEmpty(results);
    }
}
