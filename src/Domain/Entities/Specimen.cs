using SpecimenCheckinApi.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpecimenCheckinApi.Domain.Entities;
public class Specimen
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid ManifestId { get; set; }

    [ForeignKey(nameof(ManifestId))]
    public Manifest Manifest { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Patient { get; set; } = string.Empty;

    [Required]
    public SpecimenStatus Status { get; set; }

    public ICollection<Discrepancy> Discrepancies { get; set; } = new List<Discrepancy>();
}
