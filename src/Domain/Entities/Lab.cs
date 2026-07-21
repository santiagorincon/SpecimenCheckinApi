using System.ComponentModel.DataAnnotations;

namespace SpecimenCheckinApi.Domain.Entities;
public class Lab
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Manifest> Manifests { get; set; } = new List<Manifest>();

    public ICollection<User> Users { get; set; } = new List<User>();
}