using System.ComponentModel.DataAnnotations;

namespace BeautySalonAPI.DTO;

public record ClientRequest(
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(150), Phone] string Phone);
public record ClientDto(int Id, string Name, string Phone);

public record MasterRequest(
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(150)] string Specialty);
public record MasterDto(int Id, string Name, string Specialty);

public record ServiceRequest(
    [Required, MaxLength(150)] string Name,
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ParseLimitsInInvariantCulture = true)] decimal Price,
    [Range(1, int.MaxValue)] int DurationMinutes);
public record ServiceDto(int Id, string Name, decimal Price, int DurationMinutes);

public record AppointmentRequest(
    [Range(1, int.MaxValue)] int ClientId,
    [Range(1, int.MaxValue)] int MasterId,
    [Range(1, int.MaxValue)] int ServiceId,
    [Required] DateTime? Date);
public record AppointmentDto(int Id, int ClientId, int MasterId, int ServiceId, DateTime Date, string Client, string Master, string Service);


