using SpecimenCheckinApi.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpecimenCheckinApi.Domain.Entities;
public class Manifest
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid LabId { get; set; }

    [ForeignKey(nameof(LabId))]
    public Lab Lab { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    public ManifestStatus Status { get; set; }

    public DateTime? SentAt { get; set; }

    public ICollection<Specimen> Specimens { get; set; } = new List<Specimen>();

    public ICollection<Discrepancy> Discrepancies { get; set; } = new List<Discrepancy>();
}