


namespace ArticleHub.Persistence.EntityConfigurations
{
    internal class ArticleActorEntityConfiguration : IEntityTypeConfiguration<ArticleActor>
    {
        public void Configure(EntityTypeBuilder<ArticleActor> builder)
        {
            builder.HasKey(e => new { e.ArticleId, e.PersonId, e.Role });
            builder.HasIndex(e => new { e.ArticleId, e.PersonId, e.Role }).IsUnique();
            builder.Property(e => e.Role).HasEnumConversion().HasDefaultValue(UserRoleType.AUT);
            builder.HasOne<Article>()
                .WithMany(a=> a.Actors)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Person)
                .WithMany()
                .HasForeignKey(aa => aa.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
