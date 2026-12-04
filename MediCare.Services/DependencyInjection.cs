using MediCare.Services.Interfaces;
using MediCare.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IDoctorScheduleService, DoctorScheduleService>();
        services.AddScoped<IDoctorDirectoryService, DoctorDirectoryService>();

        services.AddScoped<IMedicalRecordService, MedicalRecordService>();
        services.AddScoped<IPrescriptionService, PrescriptionService>();
        services.AddScoped<IMedicalDocumentService, MedicalDocumentService>();
        services.AddScoped<IDoctorCertificateService, DoctorCertificateService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IPatientProfileService, PatientProfileService>();
        services.AddScoped<IPatientSummaryService, PatientSummaryService>();
        services.AddScoped<MediCare.Services.AdminManagement.IAdminPatientService, MediCare.Services.AdminManagement.AdminPatientService>();
        services.AddScoped<MediCare.Services.AdminManagement.IAdminSpecializationService, MediCare.Services.AdminManagement.AdminSpecializationService>();
        services.AddScoped<MediCare.Services.AdminManagement.IAdminSettingsService, MediCare.Services.AdminManagement.AdminSettingsService>();
        services.AddScoped<MediCare.Services.AdminManagement.IAdminAppointmentService, MediCare.Services.AdminManagement.AdminAppointmentService>();
        services.AddScoped<MediCare.Services.Reporting.IReportService, MediCare.Services.Reporting.ReportService>();
        services.AddScoped<IAdminDoctorService, AdminDoctorService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}