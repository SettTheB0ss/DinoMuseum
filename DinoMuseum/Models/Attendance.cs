using System;
using System.ComponentModel.DataAnnotations;

namespace DinoMuseum.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int VisitorsCount { get; set; }
    }
}