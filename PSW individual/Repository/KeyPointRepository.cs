using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;

namespace PSW_individual.Repository
{
    public class KeyPointRepository : BaseRepository<KeyPoint>
    {
        public KeyPointRepository(ApplicationContext context) : base(context)
        {
        }

    }
}
