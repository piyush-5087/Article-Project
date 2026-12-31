using Blocks.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Review.Domain.Assets.ValueObjects;

public class AssetName:StringValueObject
{
    private AssetName(string value) => Value = value;
    public static AssetName FromAssetType(AssetTypeDefinition assetType)
        => new AssetName(assetType.Name.ToString());
}
