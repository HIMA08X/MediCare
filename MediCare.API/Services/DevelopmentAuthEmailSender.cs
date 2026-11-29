using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MediCare.API.Options;

namespace MediCare.API.Services;

public sealed class DevelopmentAuthEmailSender : IAuthEmailSender
{
    private readonly ILogger<DevelopmentAuthEmailSender> _logger;
    private readonly FrontendOptions _options;

    public DevelopmentAuthEmailSender(
        ILogger<DevelopmentAuthEmailSender> logger,
        IOptions<FrontendOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    public Task SendConfirmationAsync(
        string email,
        string fullName,
        string token,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(
            "/confirm-email",
            email,
            token);

        _logger.LogInformation(
            "LOCAL EMAIL: Confirmation link for {Email} ({FullName}): {Url}",
            email,
            fullName,
            url);

        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(
        string email,
        string fullName,
        string token,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(
            "/reset-password",
            email,
            token);

        _logger.LogInformation(
            "LOCAL EMAIL: Password reset link for {Email} ({FullName}): {Url}",
            email,
            fullName,
            url);

        return Task.CompletedTask;
    }

    private string BuildUrl(
        string path,
        string email,
        string token)
    {
        if (!Uri.TryCreate(
                _options.BaseUrl,
                UriKind.Absolute,
                out var baseUri))
        {
            throw new InvalidOperationException(
                "Frontend:BaseUrl must be a valid absolute URL.");
        }

        var endpoint = new Uri(
            baseUri,
            path.TrimStart('/'));

        var encodedToken = WebEncoders.Base64UrlEncode(
            System.Text.Encoding.UTF8.GetBytes(token));

        return QueryHelpers.AddQueryString(
            endpoint.ToString(),
            new Dictionary<string, string?>
            {
                ["email"] = email,
                ["token"] = encodedToken
            });
    }
}