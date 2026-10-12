using Redis.OM.Modeling;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.Redis;

public class Entity
{
    [RedisIdField]
    [Indexed]
    public int Id { get; set; }
}
