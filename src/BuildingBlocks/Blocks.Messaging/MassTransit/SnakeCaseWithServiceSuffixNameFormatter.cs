using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.Messaging.MassTransit;

public class SnakeCaseWithServiceSuffixNameFormatter:SnakeCaseEndpointNameFormatter
{
    readonly string _serviceName;

    public SnakeCaseWithServiceSuffixNameFormatter(string serviceName)
    {
        if (string.IsNullOrEmpty(serviceName))
            throw new ArgumentNullException("Service name must be provided", nameof(serviceName));
        _serviceName = serviceName.Trim().ToLowerInvariant();
    }
 
    public override string SanitizeName(string name)
    {
        name = name.Replace("EventHandler", "")
            .Replace("Handler", "");
        name = base.SanitizeName(name);

        return $"{name}.{_serviceName}";
    }
}
