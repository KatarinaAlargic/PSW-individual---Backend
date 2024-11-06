using PSW_individual.Model;
using System.Xml.Linq;

namespace PSW_individual.DTO
{
    public class KeyPointDTO
    {
        public long? Id { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string? PicturePath { get; set; }
        public IFormFile PictureFile { get; set; }
        public KeyPointDTO()
        {
        }

        public KeyPointDTO(long? id, double latitude, double longitude, string name, string description, string? picturePath, IFormFile pictureFile)
        {
            Id = id;
            Latitude = latitude;
            Longitude = longitude;
            Name = name;
            Description = description;
            PicturePath = picturePath;
            PictureFile = pictureFile;
        }

        public static KeyPointDTO ConvertToDTO(KeyPoint keyPoint)
        {
            return new KeyPointDTO
            {
                Id = keyPoint.Id,
                Name = keyPoint.Name,
                Description = keyPoint.Description,
                Latitude = keyPoint.Location.Latitude,
                Longitude = keyPoint.Location.Longitude,
                PicturePath = keyPoint.PicturePath,
                PictureFile = null
            };
        }

        public static List<KeyPointDTO> ConvertToDTOList(List<KeyPoint> keyPoints)
        {
            List<KeyPointDTO> keyPointDTOs = keyPoints.Select(keyPoint => ConvertToDTO(keyPoint)).ToList();
            return keyPointDTOs;
        }

    }
}
