using PSW_individual.DTO;
using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface IGradeService
    {
        Grade Add(GradeDTO gradeDTO, User loggedUser);
        List<Grade> GetByTourId(long tourId);
     
    }
}
