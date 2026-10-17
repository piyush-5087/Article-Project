using Blocks.Exceptions;
using Redis.OM.Searching;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.Redis;

public static class Extensions
{
    public static async Task<T> GetByIdOrThrowAsync<T> (this IRedisCollection<T> collection, int id)
    {
        var entity = await collection.FindByIdAsync(id.ToString());

        if (entity is null)
            throw new NotFoundException($"{typeof(T).Name} not found");

        return entity!;
    }
}
