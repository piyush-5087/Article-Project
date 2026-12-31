using Articles.Abstractions.Enums;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.Security
{
    public static class Extensions
    {
        public static TBuilder RequireRoleAuthorization<TBuilder>(this TBuilder builder, params string[] roles)
            where TBuilder : IEndpointConventionBuilder
            => builder.RequireAuthorization(policy => policy.RequireRole(roles));

        public static TBuilder RequireRoleAuthorization<TBuilder>(this TBuilder builder, params UserRoleType[] roles)
            where TBuilder : IEndpointConventionBuilder
            => builder.RequireAuthorization(policy => policy.RequireRole(roles.Select(r => r.ToString()).ToArray()));
    }
}
