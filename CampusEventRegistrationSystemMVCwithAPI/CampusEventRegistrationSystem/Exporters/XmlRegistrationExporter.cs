using CampusEventRegistrationSystem.Models;
using System.Xml.Serialization;

namespace CampusEventRegistrationSystem.Exporters
{
    public class XmlRegistrationExporter : IRegistrationExporter
    {
        public byte[] Export(List<Registration> registrations)
        {
            var serializer = new XmlSerializer(typeof(List<Registration>));

            using var memoryStream = new MemoryStream();

            serializer.Serialize(memoryStream, registrations);

            return memoryStream.ToArray();
        }
    }
}