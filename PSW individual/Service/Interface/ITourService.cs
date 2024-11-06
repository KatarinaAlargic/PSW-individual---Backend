using PSW_individual.DTO;
using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface ITourService
    {
        Tour Add(TourDTO tourDTO, User loggedUser);
        Tour Get(long id);
        Tour GetByStatus(string status);
        Tour GetByAuthorId(long authorId);
        void AddKeyPoint(long tourId, KeyPointDTO keyPointDTO);

    }
}
