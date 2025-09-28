using PSW_individual.Model.Enums;
using PSW_individual.Model;

namespace PSW_individual.DTO
{
    public class TourDTO
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public long CategoryId { get; set; }
        public string DateTime { get; set; }
        public string Difficulty { get; set; }
        public string? Status { get; set; }
        public long? AuthorId { get; set; }
        public string? AuthorFullName { get; set; }
        public string? CategoryName { get; set; }
        public List<KeyPointDTO>? KeyPoints { get; set; }

        public TourDTO() { }

        public TourDTO(long? id, string name, string description, double price, long categoryId, string dateTime, string difficulty, string? status, long? authorId, string? authorFullName, string? categoryName, List<KeyPointDTO>? keyPoints)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
            DateTime = dateTime;
            Difficulty = difficulty;
            Status = status;
            AuthorId = authorId;
            AuthorFullName = authorFullName;
            CategoryName = categoryName;
            KeyPoints = keyPoints;
        }

        public static TourDTO ConvertToDTO(Tour tour)
        {
            return new TourDTO
            {
                Id = tour.Id,
                Name = tour.Name,
                Description = tour.Description,
                Price = tour.Price,
                CategoryId = tour.CategoryId,
                Difficulty = tour.Difficulty.ToString(),
                Status = tour.Status.ToString(),
                DateTime = tour.DateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                AuthorId = tour.AuthorId,
                AuthorFullName = (tour.Author != null) ? tour.Author.Name + " " + tour.Author.Surname : "",
                CategoryName = (tour.Category != null) ? tour.Category.Name : "",
                KeyPoints = KeyPointDTO.ConvertToDTOList(tour.KeyPoints)
            };
        }

        public static List<TourDTO> ConvertToDTOList(List<Tour> tours)
        {
            List<TourDTO> tourDTOs = tours.Select(tour => ConvertToDTO(tour)).ToList();
            return tourDTOs;
        }


    }
}
