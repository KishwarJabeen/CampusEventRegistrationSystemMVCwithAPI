using CampusEventRegistrationSystem.Models;
using System.Text;

namespace CampusEventRegistrationSystem.Exporters
{
    public class CsvRegistrationExporter : IRegistrationExporter
    {
        public byte[] Export(List<Registration> registrations)
        {
            var csv = new StringBuilder();

            csv.AppendLine("RegistrationId,StudentName,Email,ContactNumber,RegistrationDate,NumberOfParticipants,ParticipationType,Comments,EventId");

            foreach (var item in registrations)
            {
                csv.AppendLine(
                    $"{item.RegistrationId}," +
                    $"\"{item.StudentName}\"," +
                    $"\"{item.Email}\"," +
                    $"\"{item.ContactNumber}\"," +
                    $"{item.RegistrationDate:dd-MMM-yyyy HH:mm:ss}," +
                    $"{item.NumberOfParticipants}," +
                    $"\"{item.ParticipationType}\"," +
                    $"\"{item.Comments}\"," +
                    $"{item.EventId}"
                );
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }
    }
}