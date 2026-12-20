using BeautySalonAPI.Models;

namespace BeautySalonAPI.DTO;

public static class Mapping
{
    public static ClientDto ToDto(this Client x) =>
        new(x.Id, x.Name, x.Phone);

    public static Client ToModel(this ClientRequest dto)
    {
        var item = new Client();
        dto.ApplyTo(item);
        return item;
    }

    public static void ApplyTo(this ClientRequest dto, Client item)
    {
        item.Name = dto.Name.Trim();
        item.Phone = dto.Phone.Trim();
    }

    public static MasterDto ToDto(this Master x) =>
        new(x.Id, x.Name, x.Specialty);

    public static Master ToModel(this MasterRequest dto)
    {
        var item = new Master();
        dto.ApplyTo(item);
        return item;
    }

    public static void ApplyTo(this MasterRequest dto, Master item)
    {
        item.Name = dto.Name.Trim();
        item.Specialty = dto.Specialty.Trim();
    }

    public static ServiceDto ToDto(this Service x) =>
        new(x.Id, x.Name, x.Price, x.DurationMinutes);

    public static Service ToModel(this ServiceRequest dto)
    {
        var item = new Service();
        dto.ApplyTo(item);
        return item;
    }

    public static void ApplyTo(this ServiceRequest dto, Service item)
    {
        item.Name = dto.Name.Trim();
        item.Price = dto.Price;
        item.DurationMinutes = dto.DurationMinutes;
    }

    public static AppointmentDto ToDto(this Appointment x) =>
        new(x.Id, x.ClientId, x.MasterId, x.ServiceId, x.Date, x.Client.Name, x.Master.Name, x.Service.Name);

    public static Appointment ToModel(this AppointmentRequest dto)
    {
        var item = new Appointment();
        dto.ApplyTo(item);
        return item;
    }

    public static void ApplyTo(this AppointmentRequest dto, Appointment item)
    {
        item.ClientId = dto.ClientId;
        item.MasterId = dto.MasterId;
        item.ServiceId = dto.ServiceId;
        item.Date = dto.Date!.Value;
    }
}
