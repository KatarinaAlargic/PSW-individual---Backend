using PSW_individual.Model;

namespace PSW_individual.EventSourcing.Infrastructure
{
    public class DomainEventEntity : Entity
    {
        public long EventId { get; set; }
        public long AggregateId { get; set; }
        public string EventType { get; set; }
        public DateTime OccurredOn { get; set; }
        public string Data { get; set; }

        public DomainEventEntity() { }

        public DomainEventEntity(int eventId, int aggregateId, string eventType, DateTime occurredOn, string data)
        {
            EventId = eventId;
            AggregateId = aggregateId;
            EventType = eventType;
            OccurredOn = occurredOn;
            Data = data;
        }
    }
}
