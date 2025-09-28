namespace PSW_individual.Model
{
    public class TourCategory : Entity
    {
        public string Name { get; set; }

        public TourCategory()
        {
        }
        public TourCategory(string name)
        {
            Name = name;
        }
    }
}
