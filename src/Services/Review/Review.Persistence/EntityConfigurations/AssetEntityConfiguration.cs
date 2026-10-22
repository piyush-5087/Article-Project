

using Review.Domain.Assets;

namespace Review.Persistence.EntityConfigurations;

internal class AssetEntityConfiguration : EntityConfiguration<Asset>
{
    public override void Configure(EntityTypeBuilder<Asset> builder)
    {
        base.Configure(builder);

        builder.Property(e => e.Type).HasEnumConversion().IsRequired();
        builder.Property(e => e.State).HasEnumConversion().IsRequired();

        builder.ComplexProperty(o => o.Name, builder =>
        {
            builder.Property(n => n.Value)
            .HasColumnName(builder.Metadata.PropertyInfo!.Name)
            .HasMaxLength(MaxLength.C64).IsRequired();
        });

        builder.HasOne(d => d.Article).WithMany(p => p.Assets)
            .HasForeignKey(d => d.Article.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.TypeDefinition).WithMany()
            .HasForeignKey(e => e.Type)
            .HasPrincipalKey(e => e.Name)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.ComplexProperty(e => e.File, fileBuilder =>
        {
            new FileEntityConfiguration().Configure(fileBuilder);

        });


    }
}
