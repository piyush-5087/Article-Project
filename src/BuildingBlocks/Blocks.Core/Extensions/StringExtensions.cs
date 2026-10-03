using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.Core.Extensions;

public static class StringExtensions
{
    public static string FormatWith(this string @this, params object[] additionalArgs)
        => string.Format(@this, additionalArgs);

    public static string FormatWith(this string @this, object arg)
        => string.Format(@this, arg);
}
