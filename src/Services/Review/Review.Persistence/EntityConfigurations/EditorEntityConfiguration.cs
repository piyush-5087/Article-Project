using Review.Domain.Reviewers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Review.Persistence.EntityConfigurations;

public class EditorEntityConfiguration:IEntityTypeConfiguration<Editor>
{

    public void Configure(EntityTypeBuilder<Editor> builder)
    {
        builder.HasBaseType<Reviewer>();
    }
}
