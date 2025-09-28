namespace PSW_individual.Model
{
    public class Purchase : Entity
    {
        public long TouristId { get; set; }
        public User Tourist { get; set; }
        public long TourId { get; set; }
        public Tour Tour { get; set; }
        public DateTime DateTime { get; set; }

        public Purchase() { }

        public Purchase(long touristId, User tourist, long tourId, Tour tour, DateTime dateTime)
        {
            TouristId = touristId;
            Tourist = tourist;
            TourId = tourId;
            Tour = tour;
            DateTime = dateTime;
        }

        public Purchase(long touristId, long tourId, DateTime dateTime)
        {
            TouristId = touristId;
            TourId = tourId;
            DateTime = dateTime;
        }
    }
}
