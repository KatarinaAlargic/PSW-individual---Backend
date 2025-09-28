using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Enum;

namespace PSW_individual.EventSourcing.Model.Problem
{
    public class ProblemStatusChanged : DomainEvent
    {
        public ProblemStatusChanged(long aggregateId, ProblemStatus status)
        : base(aggregateId)
        {
            Status = status;

        }

        private ProblemStatusChanged() : base()
        {
        }


        public ProblemStatus Status { get; private set; }

    }
}
