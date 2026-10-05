using Articles.Abstractions.Enums;
using Blocks.Domain.ValueObjects;
using Submission.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.ValueObjects;

public class FileName : StringValueObject
{

    private FileName(string value)
    {
        Value = value;
    }

    public static FileName FromAsset(Asset asset, FileExtension extension)
    {
        var assetName = asset.Name.Value;
        return new FileName($"{assetName}.{extension}");
    }
}
