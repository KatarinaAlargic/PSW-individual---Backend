using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Enum;

namespace PSW_individual.EventSourcing.Model.Problem
{
    public class ProblemCreated : DomainEvent
    {
        public ProblemCreated(long aggregateId, string name, string description, ProblemStatus status, long userId, long tourId)
        : base(aggregateId)
        {
            Name = name;
            Description = description;
            Status = status;
            UserId = userId;
            TourId = tourId;

        }

        private ProblemCreated() : base()
        {
        }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public ProblemStatus Status { get; private set; }
        public long UserId { get; private set; }
        public long TourId { get; private set; }
    }
}
