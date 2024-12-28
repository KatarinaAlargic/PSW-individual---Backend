namespace PSW_individual.Service.Interface
{
    public interface IJobService
    {
        void RemindTouristsAboutTour(long id);
        void SendMonthlyReports();
    }
}
