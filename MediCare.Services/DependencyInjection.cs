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
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IAdminDoctorService, AdminDoctorService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}