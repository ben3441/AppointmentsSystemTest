using System.ComponentModel.DataAnnotations;

namespace SixBee.App.ViewModels;

public class AppointmentEditViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(200, ErrorMessage = "Name must be 200 characters or fewer.")]
    [Display(Name = "Name")]
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Appointment date and time is required.")]
    [Display(Name = "Appointment Date and Time")]
    public DateTime? AppointmentDateTime { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    [Display(Name = "Desc")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact number is required.")]
    [MaxLength(20, ErrorMessage = "Contact number must be 20 characters or fewer.")]
    [Phone(ErrorMessage = "Please enter a valid contact number.")]
    [Display(Name = "Contact Number")]
    public string ContactNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [MaxLength(254, ErrorMessage = "Email must be 254 characters or fewer.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email Address")]
    public string EmailAddress { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AppointmentDateTime.HasValue && AppointmentDateTime.Value <= DateTime.Now)
        {
            yield return new ValidationResult(
                "Appointment date must be in the future.",
                new[] { nameof(AppointmentDateTime) });
        }
    }
}
