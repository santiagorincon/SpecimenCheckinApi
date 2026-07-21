using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpecimenCheckinApi.Application.DTOs;
public class DiscrepancyDto
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? SpecimenId { get; set; }

    public DiscrepancyType Type { get; set; }

    public DiscrepancyStatus Status { get; set; }
}
