using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Enum;

namespace PSW_individual.EventSourcing.Model.Problem
{
    public class ProblemReturned : DomainEvent
    {
        public ProblemReturned(long aggregateId, ProblemStatus status, long authorId)
        : base(aggregateId)
        {
            Status = status;
            AuthorId = authorId;
        }

        private ProblemReturned() : base()
        {
        }

        public ProblemStatus Status { get; private set; }
        public long AuthorId { get; private set; }

    }
}
