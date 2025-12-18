using System;

namespace KYRSACH_OOP.Domain
{
    public abstract class BaseDomainEntity
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
    }
}