using System;

namespace Backend_V02.Domain.Entities;

public abstract class EntityBase
{
    protected EntityBase()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }
}
