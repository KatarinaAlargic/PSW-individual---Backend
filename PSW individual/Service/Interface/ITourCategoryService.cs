using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface ITourCategoryService
    {
        IEnumerable<TourCategory> GetAll();
    }
}
