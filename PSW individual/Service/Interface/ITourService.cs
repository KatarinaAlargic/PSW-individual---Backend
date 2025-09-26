using PSW_individual.DTO;
using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface ITourService
    {
        Tour Add(TourDTO tourDTO, User loggedUser);
        Tour Get(long id);
        List<Tour> GetByAuthorAndStatus(User loggedAuthor, string status);
        void AddKeyPoint(long tourId, KeyPointDTO keyPointDTO);
        void  Publish(User user, long tourId);
        void Cancel(User user, long tourId);
        List<Tour> GetAllPublished();
        bool DidHappenInLastMonth(long tourId);
        List<Tour> GetByRewardedAuthor();
    }
}
