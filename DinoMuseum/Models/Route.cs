using System.ComponentModel.DataAnnotations;

namespace DinoMuseum.Models
{
    public class Route
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public string Halls { get; set; } 
        public string RouteDetails { get; set; }
    }
}