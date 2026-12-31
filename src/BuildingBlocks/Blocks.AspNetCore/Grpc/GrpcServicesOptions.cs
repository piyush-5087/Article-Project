using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Blocks.AspNetCore.Grpc;

public class GrpcServicesOptions
{
    public GrpcRetrySettings Retry { get; init; } = null!;
    public Dictionary<string, GrpcServiceSettings> Services { get; init; } = null!;
}


public class GrpcServiceSettings
{
    public string Url {  get; set; }
    public bool EnableRetry {  get; set; }
}

public class GrpcRetrySettings
{
    [Range(1,10)]
    public int Count1 { get; init; }

    [Range(10, 10000)]
    public int InitialDelayMs { get; init; }  // time in milliseconds
}