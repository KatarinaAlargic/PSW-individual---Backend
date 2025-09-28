using Microsoft.EntityFrameworkCore;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Model.Enums;

namespace PSW_individual.Repository
{
    public class GradeRepository : BaseRepository<Grade>
    {
        public GradeRepository(ApplicationContext context) : base(context)
        {
        }
        public List<Grade> GetByTourId(long tourId)
        {
            return ApplicationContext.Grades.Include(x => x.User).Where(x => x.TourId == tourId && !x.Deleted).ToList();
        }
        public Grade? GetByTourIdAndUserId(long tourId, long userId)
        {
            return ApplicationContext.Grades.Where(x => x.TourId == tourId && x.UserId == userId && !x.Deleted).FirstOrDefault();
        }


        public AvgGradeDTO? GetAvgGradeByTourId(long tourId)
        {
            return ApplicationContext.Grades
               .Where(x => x.TourId == tourId && !x.Deleted)
               .GroupBy(x => 1) // group all into one group
               .Select(g => new AvgGradeDTO
               {
                   AvgValue = g.Average(x => (double)x.Value),
                   Count = g.Count(),
               })
               .FirstOrDefault() ?? new AvgGradeDTO { Count = 0, AvgValue = 0 };
        }

        public List<AvgGradeDTO> GetMinAndMaxAvgGradeByAuthorId(long authorId) //if null napisi nemate prodatih tura prosli mesec
        {
            DateTime firstOfThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime firstOfLastMonth = firstOfThisMonth.AddMonths(-1);

            List<Grade> grades = ApplicationContext.Grades
                .Include(x => x.Tour)
                .Where(x => x.Tour.DateTime >= firstOfLastMonth && x.Tour.DateTime < firstOfThisMonth && x.Tour.AuthorId == authorId && !x.Deleted)
                .ToList();

            List<AvgGradeDTO> avgGradesByAuthor = ApplicationContext.Grades
                .Include(x => x.Tour)
                .Where(x => x.Tour.DateTime >= firstOfLastMonth && x.Tour.DateTime < firstOfThisMonth && x.Tour.AuthorId == authorId && !x.Deleted)
                .GroupBy(x => x.TourId)
                .Select(g => new AvgGradeDTO
                {
                    TourId = g.Key,
                    TourName = g.First().Tour.Name,
                    AvgValue = g.Average(x => (double)x.Value),
                    Count = g.Count(), //tour info
                })
               .ToList();
            if (grades == null || grades.Count == 0)
            {
                return new List<AvgGradeDTO>();

            }

            double minValue = avgGradesByAuthor.Min(g => g.AvgValue);
            double maxValue = avgGradesByAuthor.Max(g => g.AvgValue);

            var result = avgGradesByAuthor
                .Where(g => g.AvgValue == minValue || g.AvgValue == maxValue)
                .ToList();

            return result;

        }
        /*   public AvgGradeDTO? GetMaxAvgGradeByAuthorId(long authorId)
          {
              return ApplicationContext.Grades
                 .Where(x => x.TourId == tourId && !x.Deleted)
                 .GroupBy(x => 1) // group all into one group
                 .Select(g => new AvgGradeDTO
                 {
                     AvgValue = g.Average(x => (double)x.Value),
                     Count = g.Count(),
                 })
                 .FirstOrDefault() ?? new AvgGradeDTO { Count = 0, AvgValue = 0 };
          }

          */
    }
}
