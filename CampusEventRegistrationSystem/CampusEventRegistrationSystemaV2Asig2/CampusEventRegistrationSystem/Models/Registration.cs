
using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistrationSystem.Models
{
    public class Registration
    {
        [Key] public int RegistrationId { get; set; }

        [Required] public string StudentName { get; set; } = string.Empty;

        [Required] [EmailAddress]  public string Email { get; set; } = string.Empty;

        [Required]  public string ContactNumber { get; set; } = string.Empty;

        [Required] [Range(1, int.MaxValue)] public int NumberOfParticipants { get; set; }

        [Required]  public string ParticipationType { get; set; } = string.Empty;

        public string? Comments { get; set; }

        // Foreign Key
        public int EventId { get; set; }

        // Navigation Property
        public Event? Event { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
