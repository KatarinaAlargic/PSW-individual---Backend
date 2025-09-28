namespace PSW_individual.DTO
{
    public class ProblemDTO
    {
        public long TouristId { get; set; }
        public long TourId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ProblemDTO()
        {
        }

        public ProblemDTO(long touristId, long tourId, string name, string description)
        {
            TouristId = touristId;
            TourId = tourId;
            Name = name;
            Description = description;
        }
    }
}
