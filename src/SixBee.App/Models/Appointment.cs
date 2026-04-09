using System.ComponentModel.DataAnnotations;

namespace SixBee.App.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string PatientName { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset AppointmentDateTime { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(254)]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
