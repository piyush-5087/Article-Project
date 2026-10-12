using Blocks.Redis;
using Journals.Domain.Journals.ValueObjects;
using Redis.OM.Modeling;
using System;
using System.Collections.Generic;
using System.Text;

namespace Journals.Domain.Journals;

[Document(StorageType=StorageType.Json)]
public class Section:Entity
{
    [Indexed]
    public required string Name {  get; set; }
    public required string Description {  get; set; }

    public List<SectionEditor> EditorRoles { get; set; } = new(); 
}
