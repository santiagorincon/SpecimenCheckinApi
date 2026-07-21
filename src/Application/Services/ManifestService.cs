using SpecimenCheckinApi.Application.DTOs;
using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Enums;
using SpecimenCheckinApi.Domain.Interfaces;

namespace SpecimenCheckinApi.Application.Services;

public class ManifestService : IManifestService
{
    private readonly IManifestRepository _manifestRepository;
    private readonly ISpecimenRepository _specimenRepository;
    private readonly IDiscrepancyRepository _discrepancyRepository;

    public ManifestService(
        IManifestRepository manifestRepository,
        ISpecimenRepository specimenRepository,
        IDiscrepancyRepository discrepancyRepository)
    {
        _manifestRepository = manifestRepository;
        _specimenRepository = specimenRepository;
        _discrepancyRepository = discrepancyRepository;
    }

    public async Task<List<ManifestDto>> GetManifests(Guid labId)
    {
        var manifests = await _manifestRepository.GetByLabAsync(labId);

        return manifests.Select(m => new ManifestDto
        {
            Id = m.Id,
            Code = m.Code,
            Status = m.Status,
            SentAt = m.SentAt,
            TotalSpecimens = m.Specimens.Count,
            ReceivedSpecimens = m.Specimens.Count(s => s.Status == SpecimenStatus.Received),
            OpenDiscrepancies = m.Discrepancies.Count(d => d.Status == DiscrepancyStatus.Open)
        }).ToList();
    }

    public async Task<ManifestDetailDto?> GetManifest(Guid manifestId, Guid labId)
    {
        var manifest = await _manifestRepository.GetByIdAsync(manifestId, labId);

        if (manifest == null)
            return null;

        return new ManifestDetailDto
        {
            Id = manifest.Id,
            Code = manifest.Code,
            Status = manifest.Status,
            SentAt = manifest.SentAt,
            TotalSpecimens = manifest.Specimens.Count,
            ReceivedSpecimens = manifest.Specimens.Count(s => s.Status == SpecimenStatus.Received),
            OpenDiscrepancies = manifest.Discrepancies.Count(d => d.Status == DiscrepancyStatus.Open),

            Specimens = manifest.Specimens
                .Select(s => new SpecimenDto
                {
                    Id = s.Id,
                    Code = s.Code,
                    Patient = s.Patient,
                    Status = s.Status
                })
                .OrderBy(s => s.Code)
                .ToList(),
            Discrepancies = manifest.Discrepancies
                .Select(d => new DiscrepancyDto
                {
                    Id = d.Id,
                    SpecimenId = d.SpecimenId,
                    Status = d.Status,
                    Type = d.Type
                }).ToList()
        };
    }

    public async Task ReceiveSpecimen(Guid manifestId, Guid specimenId, Guid labId)
    {
        var specimen = await _specimenRepository.GetByIdAsync(manifestId, specimenId, labId);

        if (specimen == null)
            throw new Exception("Specimen not found.");

        if (specimen.Status == SpecimenStatus.Received)
            return;

        specimen.Status = SpecimenStatus.Received;

        if (await _discrepancyRepository.ExistsOpenAsync(specimenId))
        {
            await _discrepancyRepository.ResolveAsync(specimenId);
        }

        await _specimenRepository.SaveChangesAsync();
    }

    public async Task FlagSpecimen(Guid manifestId, Guid specimenId, Guid labId)
    {
        var specimen = await _specimenRepository.GetByIdAsync(manifestId, specimenId, labId);

        if (specimen == null)
            throw new Exception("Specimen not found.");

        specimen.Status = SpecimenStatus.Flagged;

        if (!await _discrepancyRepository.ExistsOpenAsync(specimenId))
        {
            await _discrepancyRepository.AddAsync(new Discrepancy
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestId,
                SpecimenId = specimenId,
                Status = DiscrepancyStatus.Open,
                Type = DiscrepancyType.Missing
            });
        }

        await _discrepancyRepository.SaveChangesAsync();
    }

    public async Task CloseManifest(Guid manifestId, Guid labId)
    {
        var manifest = await _manifestRepository.GetByIdAsync(manifestId, labId);

        if (manifest == null)
            throw new Exception("Manifest not found.");

        if (await _discrepancyRepository.CountOpenAsync(manifestId) > 0)
        {
            manifest.Status = ManifestStatus.ClosedWithDiscrepancy;
            await _discrepancyRepository.ResolveManifestAsync(manifestId);
        }
        else
        {
            manifest.Status = ManifestStatus.Closed;
        }


        await _manifestRepository.SaveChangesAsync();
    }
}