using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpecimenCheckinApi.Application.DTOs;
using SpecimenCheckinApi.Application.Exceptions;
using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.API.Controllers;

[ApiController]
[Authorize]
[Route("api/manifests")]
public class ManifestController : ControllerBase
{
    private readonly IManifestService _service;
    private readonly ICurrentUserService _currentUser;

    public ManifestController(
        IManifestService service,
        ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<ManifestDto>>> Get()
    {
        var manifests = await _service.GetManifests(_currentUser.LabId);

        return Ok(manifests);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ManifestDetailDto>> Get(Guid id)
    {
        var manifest = await _service.GetManifest(id, _currentUser.LabId);

        if (manifest == null)
            return NotFound();

        return Ok(manifest);
    }

    [HttpPost("{id:guid}/specimens/{sid:guid}/receive")]
    public async Task<ActionResult<ManifestDetailDto>> Receive(Guid id, Guid sid)
    {
        await _service.ReceiveSpecimen(id, sid, _currentUser.LabId);

        var manifest = await _service.GetManifest(id, _currentUser.LabId);
        if (manifest == null)
            return NotFound();

        return Ok(manifest);
    }

    [HttpPost("{id:guid}/specimens/{sid:guid}/flag")]
    public async Task<ActionResult<ManifestDetailDto>> Flag(Guid id, Guid sid)
    {
        await _service.FlagSpecimen(id, sid, _currentUser.LabId);

        var manifest = await _service.GetManifest(id, _currentUser.LabId);
        if (manifest == null)
            return NotFound();

        return Ok(manifest);
    }

    [HttpPost("{id:guid}/close")]
    public async Task<ActionResult<ManifestDetailDto>> Close(Guid id)
    {
        await _service.CloseManifest(id, _currentUser.LabId);

        var manifest = await _service.GetManifest(id, _currentUser.LabId);
        if (manifest == null)
            return NotFound();

        return Ok(manifest);
    }
}