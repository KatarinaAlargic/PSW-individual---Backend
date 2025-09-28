namespace PSW_individual.EventSourcing.Infrastructure
{
    public abstract class DomainEvent
    {
        public DomainEvent(long aggregateId)
        {
            OccurredOn = DateTime.UtcNow;
        }

        protected DomainEvent()
        {
        }


        public DateTime OccurredOn { get; protected set; }

    }
}
