using Articles.Abstractions.Enums;
using Review.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Review.Domain.Articles;

public class ArticleActor
{
    public int ArticleId {  get; set; }
    public Article Article { get; set; } = null!;
    public int PersonId {  get; set; }
    public Person Person { get; set; } = null!;

    public UserRoleType Role { get; set; }

    public string TypeDescriminator { get; set; } = null!; // EF discriminator to manage inheritance
}
