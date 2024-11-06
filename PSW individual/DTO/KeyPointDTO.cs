namespace PSW_individual.DTO
{
    public class KeyPointDTO
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name {  get; set; }
        public string Description { get; set; }
        public string? PicturePath { get; set; }
        public IFormFile PictureFile { get; set; }
        public KeyPointDTO()
        {
        }

        public KeyPointDTO(double latitude, double longitude, string name, string description, string? picturePath, IFormFile pictureFile)
        {
            Latitude = latitude;
            Longitude = longitude;
            Name = name;
            Description = description;
            PicturePath = picturePath;
            PictureFile = pictureFile;
        }
    }
}
