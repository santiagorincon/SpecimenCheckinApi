using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpecimenCheckinApi.Domain.Entities;
public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Name { get; set; } = "";

    [Required]
    public Guid LabId { get; set; }

    [ForeignKey(nameof(LabId))]
    public Lab Lab { get; set; } = null!;

    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }
}
