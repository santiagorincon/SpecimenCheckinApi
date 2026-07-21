using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Enums;

namespace SpecimenCheckinApi.Infrastructure.Data;

public class DbSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DbSeeder(
        AppDbContext context,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public void Seed()
    {
        if (_context.Labs.Any())
            return;

        // ======================
        // LABS
        // ======================

        var labA = new Lab
        {
            Id = Guid.NewGuid(),
            Name = "Lab A"
        };

        var labB = new Lab
        {
            Id = Guid.NewGuid(),
            Name = "Lab B"
        };

        var labC = new Lab
        {
            Id = Guid.NewGuid(),
            Name = "Lab C"
        };

        _context.Labs.AddRange(labA, labB, labC);
        // ======================
        // USERS
        // ======================

        var userA = new User
        {
            Id = Guid.NewGuid(),
            Name = "User A",
            Username = "user_a",
            CreatedAt = DateTime.Now,
            LabId = labA.Id,
            PasswordHash = _passwordHasher.Hash("123456")
        };

        var userB = new User
        {
            Id = Guid.NewGuid(),
            Name = "User B",
            Username = "user_b",
            CreatedAt = DateTime.Now,
            LabId = labB.Id,
            PasswordHash = _passwordHasher.Hash("123456")
        };

        var userC = new User
        {
            Id = Guid.NewGuid(),
            Name = "User C",
            Username = "user_c",
            CreatedAt = DateTime.Now,
            LabId = labC.Id,
            PasswordHash = _passwordHasher.Hash("123456")
        };

        _context.Users.AddRange(userA, userB, userC);

        // ======================
        // MANIFESTS
        // ======================

        var manifestA1 = new Manifest
        {
            Id = Guid.NewGuid(),
            LabId = labA.Id,
            Code = "MAN-1001",
            Status = ManifestStatus.Open,
            SentAt = DateTime.UtcNow.AddHours(-5)
        };

        var manifestA2 = new Manifest
        {
            Id = Guid.NewGuid(),
            LabId = labA.Id,
            Code = "MAN-1002",
            Status = ManifestStatus.Open,
            SentAt = DateTime.UtcNow.AddHours(-2)
        };

        var manifestB1 = new Manifest
        {
            Id = Guid.NewGuid(),
            LabId = labB.Id,
            Code = "MAN-2001",
            Status = ManifestStatus.Open,
            SentAt = DateTime.UtcNow.AddHours(-8)
        };

        var manifestB2 = new Manifest
        {
            Id = Guid.NewGuid(),
            LabId = labB.Id,
            Code = "MAN-2002",
            Status = ManifestStatus.Closed,
            SentAt = DateTime.UtcNow.AddDays(-1)
        };

        _context.Manifests.AddRange(
            manifestA1,
            manifestA2,
            manifestB1,
            manifestB2);

        // ======================
        // SPECIMENS
        // ======================

        var specimens = new List<Specimen>();

        // ---------- Manifest A1 ----------
        specimens.AddRange(new[]
        {
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestA1.Id,
                Code = "SP-1001",
                Patient = "John Smith",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestA1.Id,
                Code = "SP-1002",
                Patient = "Mary Johnson",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestA1.Id,
                Code = "SP-1003",
                Patient = "David Brown",
                Status = SpecimenStatus.Pending
            }
        });

        // ---------- Manifest A2 ----------
        var flaggedSpecimen = new Specimen
        {
            Id = Guid.NewGuid(),
            ManifestId = manifestA2.Id,
            Code = "SP-2003",
            Patient = "William Wilson",
            Status = SpecimenStatus.Flagged
        };

        specimens.AddRange(new[]
        {
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestA2.Id,
                Code = "SP-2001",
                Patient = "Emma Davis",
                Status = SpecimenStatus.Received
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestA2.Id,
                Code = "SP-2002",
                Patient = "Michael Miller",
                Status = SpecimenStatus.Received
            },
            flaggedSpecimen
        });

        // ---------- Manifest B1 ----------
        specimens.AddRange(new[]
        {
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB1.Id,
                Code = "SP-3001",
                Patient = "Sophia Garcia",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB1.Id,
                Code = "SP-3002",
                Patient = "James Rodriguez",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB1.Id,
                Code = "SP-3003",
                Patient = "Olivia Martinez",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB1.Id,
                Code = "SP-3004",
                Patient = "Daniel Hernandez",
                Status = SpecimenStatus.Pending
            }
        });

        // ---------- Manifest B2 ----------
        specimens.AddRange(new[]
        {
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB2.Id,
                Code = "SP-4001",
                Patient = "Lucas Thompson",
                Status = SpecimenStatus.Received
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB2.Id,
                Code = "SP-4002",
                Patient = "Charlotte Moore",
                Status = SpecimenStatus.Received
            },
            new Specimen
            {
                Id = Guid.NewGuid(),
                ManifestId = manifestB2.Id,
                Code = "SP-4003",
                Patient = "Benjamin Taylor",
                Status = SpecimenStatus.Received
            }
        });

        _context.Specimens.AddRange(specimens);

        // ======================
        // DISCREPANCY
        // ======================

        _context.Discrepancies.Add(new Discrepancy
        {
            Id = Guid.NewGuid(),
            ManifestId = manifestA2.Id,
            SpecimenId = flaggedSpecimen.Id,
            Type = DiscrepancyType.Missing,
            Status = DiscrepancyStatus.Open
        });

        _context.SaveChanges();
    }
}
