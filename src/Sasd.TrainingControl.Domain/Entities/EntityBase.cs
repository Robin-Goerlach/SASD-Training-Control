// File: Domain/Entities/EntityBase.cs
// Purpose: Common base class for persisted domain entities.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Domain.Entities;

public abstract class EntityBase
{
    protected EntityBase()
    {
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public long Id { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public bool IsPersisted => Id > 0;

    public void AssignIdentity(long id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Identity must be positive.");
        }

        Id = id;
    }

    protected void RestoreIdentity(long id, DateTime createdAtUtc, DateTime updatedAtUtc)
    {
        AssignIdentity(id);
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    protected void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
