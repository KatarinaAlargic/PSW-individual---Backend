namespace PSW_individual.Model
{
    public class KeyPoint : Entity
    {
        public Location Location { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PicturePath { get; set; }
        public KeyPoint() { }

        public KeyPoint(Location location, string name, string description, string picturePath)
        {
            Location = location;
            Name = name;
            Description = description;
            PicturePath = picturePath;
        }
    }
}
