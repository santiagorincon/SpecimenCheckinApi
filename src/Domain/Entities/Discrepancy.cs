using SpecimenCheckinApi.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpecimenCheckinApi.Domain.Entities;

public class Discrepancy
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid ManifestId { get; set; }

    [ForeignKey(nameof(ManifestId))]
    public Manifest Manifest { get; set; } = null!;

    public Guid? SpecimenId { get; set; }

    [ForeignKey(nameof(SpecimenId))]
    public Specimen? Specimen { get; set; }

    [Required]
    public DiscrepancyType Type { get; set; }

    [Required]
    public DiscrepancyStatus Status { get; set; }
}
