using PSW_individual.Model;

namespace PSW_individual.DTO
{
    public class GradeDTO
    {
        public long? Id { get; set; }    
        public int Value {get; set;}
        public string Comment { get; set;}
        public long TourId { get; set;}
        public long? UserId { get; set;}

        public GradeDTO()
        {
        }

        public GradeDTO(int value, string comment, long tourId, long? userId)
        {
            Value = value;
            Comment = comment;
            TourId = tourId;
            UserId = userId;
        }

        public static GradeDTO ConvertToDTO(Grade grade)
        {
            return new GradeDTO
            {
                Id = grade.Id,
                Value = grade.Value,
                Comment = grade.Comment,
                TourId = grade.TourId,
                UserId = grade.UserId,
            };
        }

        public static List<GradeDTO> ConvertToDTOList(List<Grade> grades)
        {
            List<GradeDTO> gradeDTOs = grades.Select(grade => ConvertToDTO(grade)).ToList();
            return gradeDTOs;
        }
    }
}
