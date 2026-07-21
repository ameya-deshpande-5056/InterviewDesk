namespace InterviewDesk.Domain.Common;

public abstract class Entity
{
    protected Entity()
        : this(Guid.NewGuid())
    {
    }

    protected Entity(Guid id)
    {
        Id = Guard.NotEmpty(id, nameof(id));
    }

    public Guid Id { get; private set; }

    public override bool Equals(object? obj)
    {
        return obj is Entity other
            && other.GetType() == GetType()
            && other.Id == Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Id);
    }
}
