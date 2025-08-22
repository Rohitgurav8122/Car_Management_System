using System.Text.Json.Serialization;

namespace Car_Management_System.Models
{
    public class Owner
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        [JsonIgnore]


        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
