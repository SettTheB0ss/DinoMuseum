using System;
using System.ComponentModel.DataAnnotations;

namespace DinoMuseum.Models
{
    public class Exhibit
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }
        public string Hall { get; set; }  
        public string Status { get; set; } 
        public double? Height { get; set; }
        public double? Length { get; set; }
        public string Description { get; set; }
        public string? ImagePath { get; set; } 
        public DateTime AcquisitionDate { get; set; }
        public string? Age { get; set; }          
        public string? Weight { get; set; }        
        public string? DiscoveryLocation { get; set; } 
    }
}