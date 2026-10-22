using System;
using System.Collections.Generic;
using System.Text;

namespace Review.Persistence.EntityConfigurations;

internal class FileEntityConfiguration
{
    public void Configure(ComplexPropertyBuilder<Review.Domain.Assets.ValueObjects.File> builder)
    {
        builder.Property(e => e.OriginalName)
            .HasMaxLength(MaxLength.C256).HasComment("Original full file name, with extension.");
        builder.Property(e => e.FileServerId)
            .HasMaxLength(MaxLength.C64);
        builder.Property(e => e.Size).HasComment("Size of the file in kilobytes");

        builder.ComplexProperty(o => o.Extension, complexBuilder =>
        {
            complexBuilder.Property(n => n.Value)
            .HasColumnName($"{builder.Metadata.ClrType.Name}_{builder.Metadata.PropertyInfo!.Name}")
            .HasMaxLength(MaxLength.C8);
        });

        builder.ComplexProperty(o => o.Name, complexBuilder =>
        {
            complexBuilder.Property(n => n.Value)
            .HasColumnName($"{builder.Metadata.ClrType.Name}_{builder.Metadata.PropertyInfo!.Name}")
            .HasMaxLength(MaxLength.C64)
            .HasComment("Final name of the file after renaming.");
        });
    }
}

}
