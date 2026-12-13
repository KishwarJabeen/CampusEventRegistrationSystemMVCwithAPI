
using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistrationSystem.Models
{
    public class Event
    {
        [Key] public int EventId { get; set; }

        [Required]  public string EventName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        //[Required] public DateTime EventDate { get; set; }
        [Required] [DataType(DataType.Date)] public DateTime EventDate { get; set; }

        [Required] public string Venue { get; set; } = string.Empty;

        [Required] [Range(0, int.MaxValue)] public int AvailableSeats { get; set; }
    }
}
