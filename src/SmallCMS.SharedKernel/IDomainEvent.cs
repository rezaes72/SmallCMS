namespace SmallCMS.SharedKernel;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
