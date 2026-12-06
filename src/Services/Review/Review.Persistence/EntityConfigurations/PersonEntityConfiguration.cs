
using Blocks.Core.Constraints;
using Review.Domain.Reviewers;
using Review.Domain.Shared;


namespace Review.Persistence.EntityConfigurations
{
    public class PersonEntityConfiguration : EntityConfiguration<Person>
    {
        protected override bool HasGeneratedId => false;
        public override void Configure(EntityTypeBuilder<Person> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x=> x.UserId).IsUnique();

            //builder.HasIndex(p=> new {p.Email.Value, p.TypeDiscriminator}).IsUnique();
            //using raw sql here because at this moment we cannot use a value object to create a composite index
            builder.HasAnnotation(
                "RawSql:Index",
                "CREATE UNIQUE INDEX IX_Person_Email_TypeDescriminator ON Person (Email, Discriminator)");

            builder.HasDiscriminator(e => e.TypeDiscriminator)
                .HasValue<Person>(nameof(Person))
                .HasValue<Author>(nameof(Author))
                .HasValue<Reviewer>(nameof(Reviewer))
                .HasValue<Editor>(nameof(Editor));

            builder.Property(e => e.FirstName).HasMaxLength(MaxLength.C64).IsRequired();
            builder.Property(e => e.LastName).HasMaxLength(MaxLength.C64).IsRequired();
            builder.Property(e => e.Honorific).HasMaxLength(MaxLength.C32);
            builder.Property(e => e.Affiliation).HasMaxLength(MaxLength.C512).IsRequired()
                .HasComment("Institution or Organization they are assoicated with when they conduct their research.");
            builder.Property(e => e.UserId).IsRequired(false);

            builder.ComplexProperty(
                o => o.Email, builder =>
                {
                    builder.Property(n => n.Value)
                    .HasColumnName(builder.Metadata.PropertyInfo!.Name)
                    .HasMaxLength(64);
                });
        }
    }
}
