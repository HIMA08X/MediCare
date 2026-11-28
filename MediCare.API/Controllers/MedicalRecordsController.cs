using System.Security.Claims;
using MediCare.Data.Enums;
using MediCare.Services.DTOs;
using MediCare.Services.DTOs.MedicalRecords;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.API.Controllers;

[ApiController]
[Route("api/medical-records")]
[Authorize]
public sealed class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;

    public MedicalRecordsController(IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
    }

    [HttpPost]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(typeof(MedicalRecordDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateMedicalRecordRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.CreateAsync(
            userId,
            request,
            GetClientIpAddress(),
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { recordId = result.Data!.Id },
            result.Data);
    }

    [HttpPut("{recordId:guid}")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(typeof(MedicalRecordDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid recordId,
        UpdateMedicalRecordRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.UpdateAsync(
            userId,
            recordId,
            request,
            GetClientIpAddress(),
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("{recordId:guid}")]
    [ProducesResponseType(typeof(MedicalRecordDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid recordId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var result = await _medicalRecordService.GetByIdAsync(
            userId,
            role,
            recordId,
            GetClientIpAddress(),
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("my")]
    [Authorize(Policy = "PatientOnly")]
    [ProducesResponseType(typeof(PagedResultDto<MedicalRecordSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyRecords(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.GetMyRecordsAsync(
            userId,
            page,
            pageSize,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("doctor")]
    [Authorize(Policy = "DoctorOnly")]
    [ProducesResponseType(typeof(PagedResultDto<MedicalRecordSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetDoctorRecords(
        [FromQuery] Guid? patientProfileId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.GetDoctorRecordsAsync(
            userId,
            patientProfileId,
            page,
            pageSize,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("patients/{patientProfileId:guid}")]
    [Authorize(Policy = "DoctorOnly")]
    [ProducesResponseType(typeof(PagedResultDto<MedicalRecordSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPatientRecordsForDoctor(
        Guid patientProfileId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.GetPatientRecordsForDoctorAsync(
            userId,
            patientProfileId,
            page,
            pageSize,
            GetClientIpAddress(),
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result);
        }

        return Ok(result.Data);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdValue, out userId);
    }

    private string? GetClientIpAddress()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    private IActionResult MapFailure<T>(ServiceResult<T> result)
    {
        var response = new { message = result.Message };

        return result.Error switch
        {
            ServiceError.ValidationFailed => BadRequest(response),
            ServiceError.Conflict => Conflict(response),
            ServiceError.NotFound => NotFound(response),
            ServiceError.Unauthorized => Unauthorized(response),
            ServiceError.Forbidden => Forbid(),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." })
        };
    }
}