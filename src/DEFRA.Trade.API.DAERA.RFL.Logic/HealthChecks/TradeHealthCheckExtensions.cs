// Copyright DEFRA (c). All rights reserved.
// Licensed under the Open Government Licence v3.0.

using System.Diagnostics.CodeAnalysis;
using Azure.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace DEFRA.Trade.API.DAERA.RFL.Logic.HealthChecks;

[ExcludeFromCodeCoverage(Justification = "Unable to mock service provider. This can be looked at later stage")]
public static class TradeHealthCheckExtensions
{
    public static IHealthChecksBuilder AddAzureServiceBusQueueCheck(
        this IHealthChecksBuilder builder,
        RflServiceBusSettings serviceBusSettings,
        string queueName)
    {
       if (serviceBusSettings.ConnectionString is not null)
        {
            builder.AddAzureServiceBusQueue(
                name: $"ServiceBus:{queueName}",
                connectionString: serviceBusSettings.ConnectionString,
                configure: config =>
                {
                    config.UsePeekMode = false;
                },
                queueName: serviceBusSettings.QueueName,
                failureStatus: default,
                tags: default,
                timeout: default);
        }
        else
        {
            throw new InvalidOperationException("At least ServiceBus:ConnectionString must be specified");
        }

        return builder;
    }
}
