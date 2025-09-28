using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Enum;
using PSW_individual.EventSourcing.Model.Problem;
using PSW_individual.EventSourcing;
using PSW_individual.Model;
using Microsoft.EntityFrameworkCore;

namespace PSW_individual.Repository
{
    public class ProblemRepository
    {
        private readonly ApplicationContext _context;
        public ProblemRepository(ApplicationContext context)
        {
            _context = context;
        }


        public void Add(Problem problem)
        {
            _context.Problems.Add(problem);
            _context.SaveChanges();
            Save(problem);

        }

        public void Save(Problem problem)
        {
            foreach (var domainEvent in problem.Changes)    //bice 1 uvek pri cuvanju?
            {
                var serializedEvent = EventSerializer.Serialize(domainEvent);
                var eventType = domainEvent.GetType().Name;

                var eventEntry = new DomainEventEntity
                {
                    AggregateId = problem.Id,
                    EventType = eventType,
                    OccurredOn = domainEvent.OccurredOn,
                    Data = serializedEvent
                };

                _context.DomainEvents.Add(eventEntry);
            }

            _context.SaveChanges();

        }

        public Problem Get(long id)
        {
            var problem = _context.Problems.Find(id);

            if (problem == null)
            {
                return null;
            }

            ApplyEvents(problem);

            return problem;
        }


        private Problem ApplyEvents(Problem problem)
        {
            var domainEvents = _context.DomainEvents
              .Where(e => e.AggregateId == problem.Id)
              .OrderBy(e => e.OccurredOn)
              .ToList();

            foreach (var domainEvent in domainEvents)
            {
                DomainEvent deserializedEvent = EventSerializer.Deserialize(domainEvent.EventType, domainEvent.Data);
                problem.When((dynamic)deserializedEvent);
            }
            return problem;
        }


        public IEnumerable<Problem> GetAuthorsProblems(long authorId)
        {
            return _context.Problems
                 .Include(p => p.Tour)
                 .ThenInclude(t => t.Author)
                 .Where(p => p.Tour.Author.Id == authorId);

        }

        public IEnumerable<Problem> GetTouristsProblems(long touristId)
        {
            return _context.Problems
                .Where(p => p.UserId == touristId);
        }

        public IEnumerable<long> GetAllMaliciousUserIds()
        {
            return _context.Problems
                .Where(p => p.Status == ProblemStatus.Rejected)
                .GroupBy(p => p.UserId)
                .Where(g => g.Count() >= 10)
                .Select(g => g.Key)
                .ToList();
        }


        public IEnumerable<Problem> GetAll()
        {
            return _context.Problems;

        }
    }
}
