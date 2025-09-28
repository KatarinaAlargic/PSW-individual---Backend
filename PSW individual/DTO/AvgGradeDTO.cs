using PSW_individual.Model;

namespace PSW_individual.DTO
{
    public class AvgGradeDTO
    {
        public long TourId { get; set; }
        public string TourName { get; set; }
        public double AvgValue { get; set; }
        public int Count { get; set; }
        
        public AvgGradeDTO()
        {
        }

        public AvgGradeDTO(long tourId, string tourName, double avgValue, int count)
        {
            TourId = tourId;
            TourName = tourName;
            AvgValue = avgValue;
            Count = count;
        }

    }
}
