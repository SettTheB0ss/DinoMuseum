using System;
using System.ComponentModel.DataAnnotations;

namespace DinoMuseum.Models
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public int Hour { get; set; }
        public string GuideName { get; set; }
        public string RouteName { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public string RouteDetails { get; set; }
    }
}