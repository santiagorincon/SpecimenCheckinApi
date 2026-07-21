using SpecimenCheckinApi.Domain.Enums;

namespace SpecimenCheckinApi.Application.DTOs;

public class SpecimenDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Patient { get; set; } = string.Empty;

    public SpecimenStatus Status { get; set; }
}