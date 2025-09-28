
namespace PSW_individual.Model
{
    public class Grade : Entity
    {
        public int Value { get; private set; }
        public string Comment { get; private set; }
        public long TourId { get; private set; }
        public Tour Tour { get; private set; }
        public long UserId { get; private set; }
        public User User { get; private set; }

        public Grade() { }

        public Grade(int value, string comment, long tourId, long userId)
        {
            if(value < 1 ||  value > 5)
            {
                throw new ArgumentOutOfRangeException("value");
            }
            if (value < 3 && string.IsNullOrWhiteSpace(comment))
            {
                throw new ArgumentException("Grades 1 and 2 must be accompanied by a comment.");
            }

            Value = value;
            Comment = comment; 
            TourId = tourId;
            UserId = userId;
        }

     
    }

}
