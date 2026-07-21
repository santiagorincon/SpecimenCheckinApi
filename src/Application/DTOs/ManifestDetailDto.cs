using SpecimenCheckinApi.Domain.Enums;

namespace SpecimenCheckinApi.Application.DTOs;

public class ManifestDetailDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public ManifestStatus Status { get; set; }

    public DateTime? SentAt { get; set; }

    public int TotalSpecimens { get; set; }

    public int ReceivedSpecimens { get; set; }

    public int OpenDiscrepancies { get; set; }

    public List<SpecimenDto> Specimens { get; set; } = [];

    public List<DiscrepancyDto> Discrepancies { get; set; } = [];
}