using Newtonsoft.Json;
using PSW_individual.EventSourcing.Model.Problem;

namespace PSW_individual.EventSourcing.Infrastructure
{
    public class EventSerializer
    {
        public static string Serialize(DomainEvent @event)
        {
            return JsonConvert.SerializeObject(@event);
        }

        public static DomainEvent Deserialize(string eventType, string eventData)
        {
            switch (eventType)
            {
                case "ProblemCreated":
                    return JsonConvert.DeserializeObject<ProblemCreated>(eventData);
                case "ProblemStatusChanged":
                    return JsonConvert.DeserializeObject<ProblemStatusChanged>(eventData);
                case "ProblemReturned":
                    return JsonConvert.DeserializeObject<ProblemReturned>(eventData);
                default:
                    throw new InvalidOperationException($"Unknown event type: {eventType}");
            }
        }
    }
}
