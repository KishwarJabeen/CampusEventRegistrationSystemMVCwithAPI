using CampusEventRegistrationSystem.Models;
using System.Text.Json;

namespace CampusEventRegistrationSystem.Exporters
{
    public class JsonRegistrationExporter : IRegistrationExporter
    {
        public byte[] Export(List<Registration> registrations)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            return JsonSerializer.SerializeToUtf8Bytes(registrations, options);
        }
    }
}