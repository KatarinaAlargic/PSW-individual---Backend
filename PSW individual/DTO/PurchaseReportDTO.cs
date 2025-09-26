namespace PSW_individual.DTO
{
    public class PurchaseReportDTO
    {
        public long TourId { get; set; }
        public string TourName { get; set; }
        public int Count { get; set; }

        public PurchaseReportDTO() { }

        public PurchaseReportDTO(long tourId, string tourName, int count)
        {
            TourId = tourId;
            TourName = tourName;
            Count = count;
        }
    }
}
