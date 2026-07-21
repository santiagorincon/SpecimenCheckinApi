using SpecimenCheckinApi.Domain.Enums;

namespace SpecimenCheckinApi.Application.DTOs;

public class ManifestDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public ManifestStatus Status { get; set; }

    public DateTime? SentAt { get; set; }

    public int TotalSpecimens { get; set; }

    public int ReceivedSpecimens { get; set; }

    public int OpenDiscrepancies { get; set; }
}
