using PSW_individual.DTO;
using PSW_individual.Model.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PSW_individual.Model
{
    public class Tour : Entity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public TourDifficulty Difficulty { get; set; }
        public long CategoryId { get; set; }
        public TourCategory Category { get; set; }
        public double Price { get; set; }
        public DateOnly Date { get; set; }
        public TourStatus Status { get; set; }

        public long AuthorId { get; set; }
        public User Author { get; set; }

        public List<KeyPoint> KeyPoints { get; set; } = new List<KeyPoint>();

        public Tour() { }

        public Tour(string name, string description, TourDifficulty difficulty, long categoryId, TourCategory category, double price, DateOnly date, TourStatus status, long authorId, User author, List<KeyPoint> keyPoints)
        {
            Name = name;
            Description = description;
            Difficulty = difficulty;
            CategoryId = categoryId;
            Category = category;
            Price = price;
            Date = date;
            Status = status;
            AuthorId = authorId;
            Author = author;
            KeyPoints = keyPoints;
        }
        public void AddKeyPoints(List<KeyPointDTO> keyPointDTOs)
        {
            foreach (KeyPointDTO dto in keyPointDTOs)
            {
                Location location = new Location(dto.Latitude, dto.Longitude);
                KeyPoint keyPoint = new KeyPoint(location, dto.Name, dto.Description, dto.PicturePath);
                KeyPoints.Add(keyPoint);
            }
        }

        public void AddKeyPoint(KeyPointDTO keyPointDTO)
        {
            Location location = new Location(keyPointDTO.Latitude, keyPointDTO.Longitude);
            KeyPoint keyPoint = new KeyPoint(location, keyPointDTO.Name, keyPointDTO.Description, keyPointDTO.PictureFile.FileName);
            KeyPoints.Add(keyPoint);
        }

    }
}
