using System.Security.Claims;
using MediCare.Data.Enums;
using MediCare.Services.DTOs;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.API.Controllers;

[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpPost]
    [Authorize(Policy = "PatientOnly")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Book(
        [FromBody] BookAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var patientUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.BookAsync(
            patientUserId,
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new { appointmentId = result.Data });
    }

    [HttpGet("my")]
    [Authorize(Policy = "PatientOnly")]
    [ProducesResponseType(
        typeof(PagedResult<AppointmentSummaryDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyAppointments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var patientUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.GetPatientAppointmentsAsync(
            patientUserId,
            page,
            pageSize,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return Ok(result.Data);
    }

    [HttpGet("doctor")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(
        typeof(PagedResult<AppointmentSummaryDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDoctorAppointments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.GetDoctorAppointmentsAsync(
            doctorUserId,
            page,
            pageSize,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return Ok(result.Data);
    }

    [HttpPost("{appointmentId:guid}/confirm")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Confirm(
        Guid appointmentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.ConfirmAsync(
            doctorUserId,
            appointmentId,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/reject")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Reject(
        Guid appointmentId,
        [FromBody] RejectAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.RejectAsync(
            doctorUserId,
            appointmentId,
            request.Reason,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/cancel")]
    [Authorize(Policy = "PatientOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(
        Guid appointmentId,
        [FromBody] CancelAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var patientUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.CancelByPatientAsync(
            patientUserId,
            appointmentId,
            request.Reason ?? string.Empty,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/cancel/doctor")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelByDoctor(
        Guid appointmentId,
        [FromBody] StaffCancelAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.CancelByDoctorAsync(
            doctorUserId,
            appointmentId,
            request.Reason,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/cancel/admin")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelByAdmin(
        Guid appointmentId,
        [FromBody] StaffCancelAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.CancelByAdminAsync(
            adminUserId,
            appointmentId,
            request.Reason,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/reschedule")]
    [Authorize(Policy = "PatientOnly")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Reschedule(
        Guid appointmentId,
        [FromBody] RescheduleAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var patientUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.RescheduleByPatientAsync(
            patientUserId,
            appointmentId,
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return Ok(new { appointmentId = result.Data });
    }

    [HttpPost("{appointmentId:guid}/complete")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Complete(
        Guid appointmentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.CompleteAsync(
            doctorUserId,
            appointmentId,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpPost("{appointmentId:guid}/no-show")]
    [Authorize(Policy = "ApprovedDoctor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkNoShow(
        Guid appointmentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var doctorUserId))
        {
            return Unauthorized();
        }

        var result = await _appointmentService.MarkNoShowAsync(
            doctorUserId,
            appointmentId,
            cancellationToken);

        if (!result.Succeeded)
        {
            return MapFailure(result.Error, result.Message);
        }

        return NoContent();
    }

    private bool TryGetUserId(out Guid userId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue("sub");

        return Guid.TryParse(userIdValue, out userId);
    }

    private IActionResult MapFailure(ServiceError error, string? message)
    {
        var response = new { message };

        return error switch
        {
            ServiceError.ValidationFailed => BadRequest(response),
            ServiceError.NotFound => NotFound(response),
            ServiceError.Forbidden => Forbid(),
            ServiceError.Unauthorized => Unauthorized(response),
            ServiceError.Conflict => Conflict(response),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." })
        };
    }
}