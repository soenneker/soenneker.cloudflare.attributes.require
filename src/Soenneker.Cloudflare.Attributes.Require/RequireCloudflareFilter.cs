using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using Soenneker.Cloudflare.Attributes.Require.Abstract;
using Soenneker.Cloudflare.Validators.Request.Abstract;
using Soenneker.Enums.DeployEnvironment;
using Soenneker.Extensions.Configuration;
using Soenneker.Extensions.ValueTask;
using System.Threading.Tasks;

namespace Soenneker.Cloudflare.Attributes.Require;

/// <inheritdoc cref="IRequireCloudflareAttribute" />
public sealed class RequireCloudflareFilter : IRequireCloudflareAttribute
{
    private static readonly Action<ILogger, System.Net.IPAddress?, Exception?> _logBlocked =
        LoggerMessage.Define<System.Net.IPAddress?>(LogLevel.Warning, default, "Blocked non-Cloudflare request from {Ip}", new LogDefineOptions { SkipEnabledCheck = true });

    private static readonly StatusCodeResult _forbidden = new(StatusCodes.Status403Forbidden);
    private readonly ILogger<RequireCloudflareFilter> _logger;
    private readonly ICloudflareRequestValidator _validator;
    private readonly bool _exclude;

    public RequireCloudflareFilter(ILogger<RequireCloudflareFilter> logger, ICloudflareRequestValidator validator, IConfiguration config)
    {
        _logger = logger;
        _validator = validator;

        var environment = config.GetStringStrict("Environment");

        if (environment == DeployEnvironment.Local || environment == DeployEnvironment.Test)
            _exclude = true;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (_exclude)
        {
            // _logger.LogDebug("Skipping Cloudflare Origin Certificate validation in {Environment} environment", environment);
            return;
        }

        if (!await _validator.IsFromCloudflare(context.HttpContext, context.HttpContext.RequestAborted).NoSync())
        {
            if (_logger.IsEnabled(LogLevel.Warning))
                _logBlocked(_logger, context.HttpContext.Connection.RemoteIpAddress, null);
            context.Result = _forbidden;
        }
    }
}
