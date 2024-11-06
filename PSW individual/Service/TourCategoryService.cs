using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;

namespace PSW_individual.Service
{
    public class TourCategoryService : ITourCategoryService
    {
        public readonly TourCategoryRepository _tourCategoryRepository;
        public TourCategoryService(TourCategoryRepository tourCategoryRepository)
        {
            _tourCategoryRepository = tourCategoryRepository;
        }

        public IEnumerable<TourCategory> GetAll()
        {
            return _tourCategoryRepository.GetAll();
        }
    }
}
