using System.ComponentModel.DataAnnotations;
using SixBee.App.ViewModels;

namespace SixBee.App.Tests.ViewModels;

public class BookingFormViewModelTests
{
    private static List<ValidationResult> Validate(BookingFormViewModel model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void PastDate_FailsValidation()
    {
        var model = new BookingFormViewModel
        {
            PatientName = "Test",
            AppointmentDateTime = DateTime.UtcNow.AddDays(-1),
            Description = "Test",
            ContactNumber = "07700900000",
            EmailAddress = "test@example.com"
        };

        var results = Validate(model);
        Assert.Contains(results, r => r.MemberNames.Contains("AppointmentDateTime"));
    }

    [Fact]
    public void FutureDate_PassesValidation()
    {
        var model = new BookingFormViewModel
        {
            PatientName = "Test",
            AppointmentDateTime = DateTime.UtcNow.AddDays(7),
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
        var model = new BookingFormViewModel();

        var results = Validate(model);
        Assert.NotEmpty(results);
    }
}
