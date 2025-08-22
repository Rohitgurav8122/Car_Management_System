using System.Text.Json.Serialization;

namespace Car_Management_System.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }

        //Foreign key
        public int OwnerId { get; set; }

        //Navigation Property(each car belongs to 1 owner)

        [JsonIgnore]
        public Owner? Owner { get; set; }

    }
}
