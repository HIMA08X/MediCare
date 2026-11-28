using MediCare.Data.Enums;

namespace MediCare.Services.DTOs.MedicalRecords;

public sealed record PrescriptionItemRequest(
    string MedicationName,
    string Dosage,
    string Frequency,
    short DurationDays,
    string? Instructions);

public sealed record CreatePrescriptionRequest(
    Guid MedicalRecordId,
    string? Instructions,
    IReadOnlyList<PrescriptionItemRequest> Items);

public sealed record SupersedePrescriptionRequest(
    string? Instructions,
    IReadOnlyList<PrescriptionItemRequest> Items);

public sealed record CancelPrescriptionRequest(
    string Reason);

public sealed record PrescriptionItemDto(
    Guid Id,
    string MedicationName,
    string Dosage,
    string Frequency,
    short DurationDays,
    string? Instructions);

public sealed record PrescriptionDto(
    Guid Id,
    Guid MedicalRecordId,
    Guid PatientProfileId,
    string PatientName,
    Guid CreatedByDoctorId,
    string DoctorName,
    Guid? SupersedesPrescriptionId,
    int Version,
    PrescriptionStatus Status,
    string? Instructions,
    string? CancellationReason,
    DateTime CreatedAtUtc,
    IReadOnlyList<PrescriptionItemDto> Items);