using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Enum;
using PSW_individual.Model;
using System.Threading.Channels;

namespace PSW_individual.EventSourcing.Model.Problem
{
    public class Problem : EventSourcedAggregate
    {
        public int InitialVersion { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ProblemStatus Status { get; set; }
        public long TourId { get; private set; }
        public Tour Tour { get; private set; }
        public long UserId { get; private set; }
        public User User { get; private set; }
       
        public Problem()
        {
        }

        public Problem(string name, string description, long userId, long tourId)
        {
            InitialVersion = 1;
            Causes(new ProblemCreated(0, name, description, ProblemStatus.Pending, userId, tourId));   
        }

        public void Solve()
        {
            if (Status == ProblemStatus.Pending)
                Causes(new ProblemStatusChanged(Id, ProblemStatus.Solved));
        }

        public void SendOnRevision()
        {
            if (Status == ProblemStatus.Pending)
                Causes(new ProblemStatusChanged(Id, ProblemStatus.OnRevision));
        }

        public void Reject()
        {
            if (Status == ProblemStatus.OnRevision)
                Causes(new ProblemStatusChanged(Id, ProblemStatus.Rejected));
        }

        public void Return(long authorId)
        {
            if (Status == ProblemStatus.OnRevision)
                Causes(new ProblemReturned(Id, ProblemStatus.Pending, authorId));
        }


        private void Causes(DomainEvent @event)
        {
            Changes.Add(@event);
            Apply(@event);
        }

        public override void Apply(DomainEvent @event)
        {
            When((dynamic)@event);
            Version = Version + 1;
        }

        public void When(ProblemCreated problemCreated)
        {
            Name = problemCreated.Name;
            Description = problemCreated.Description;
            Status = problemCreated.Status;
            UserId = problemCreated.UserId;
            TourId = problemCreated.TourId;
        }

        public void When(ProblemStatusChanged problemSolved)
        {
            Status = problemSolved.Status;
        }

        public void When(ProblemReturned problemReturned)
        {
            Status = problemReturned.Status;
        }
    }
}
