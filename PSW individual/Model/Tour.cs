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
        public DateTime DateTime { get; set; }
        public TourStatus Status { get; set; }

        public long AuthorId { get; set; }
        public User Author { get; set; }

        public List<KeyPoint> KeyPoints { get; set; } = new List<KeyPoint>();

        public Tour() { }

        public Tour(string name, string description, TourDifficulty difficulty, long categoryId, TourCategory category, double price, DateTime dateTime, TourStatus status, long authorId, User author, List<KeyPoint> keyPoints)
        {
            Name = name;
            Description = description;
            Difficulty = difficulty;
            CategoryId = categoryId;
            Category = category;
            Price = price;
            DateTime = dateTime;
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

        public void Publish()
        {
            if (KeyPoints.Count < 2)
            {
                throw new Exception("Only tours with at least 2 key points can be published.");
            }
            if (Status != TourStatus.Draft)
            {
                throw new Exception("Only draft tours can be published.");
            }
            if (DateTime < DateTime.UtcNow)
            {
                throw new Exception("Only future tours can be published.");
            }

            Status = TourStatus.Published;
        }

        public void Cancel()
        {
            if (Status != TourStatus.Published)
            {
                throw new Exception("Only published tours can be canceled.");
            }
            if (DateTime - DateTime.UtcNow <= TimeSpan.FromHours(24)) { 
                throw new Exception("The tour can only be canceled more than 24h before it is scheduled.");
            }

            Status = TourStatus.Canceled;
        }

        internal int Count()
        {
            throw new NotImplementedException();
        }
    }
}
