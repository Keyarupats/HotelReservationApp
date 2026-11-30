namespace Model
{
    public class AmenityModel
    {
        public int AmenityId { get; set; }
        public string Name { get; set; }
        public int TierId { get; set; }

        public AmenityModel()
        {
            Name = string.Empty;
        }
    }
}
