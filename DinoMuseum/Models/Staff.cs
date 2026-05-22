using System.ComponentModel.DataAnnotations;

namespace DinoMuseum.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsAvailable { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Specialization { get; set; }
        public string? Experience { get; set; } 
        public string? Education { get; set; }
        public string? Achievements { get; set; }
        public string? WorkSchedule { get; set; } 
        public string ShortName
        {
            get
            {
                if (string.IsNullOrEmpty(FullName)) return "";

                var parts = FullName.Split(' ');
                if (parts.Length >= 3)
                {
                    return $"{parts[0]} {parts[1][0]}.{parts[2][0]}.";
                }
                else if (parts.Length == 2)
                {
                    return $"{parts[0]} {parts[1][0]}.";
                }
                return FullName;
            }
        }
    }
}