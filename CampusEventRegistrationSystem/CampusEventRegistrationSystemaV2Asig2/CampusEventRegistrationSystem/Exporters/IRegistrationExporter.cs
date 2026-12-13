using CampusEventRegistrationSystem.Models;

namespace CampusEventRegistrationSystem.Exporters
{
    public interface IRegistrationExporter
    {
        byte[] Export(List<Registration> registrations);
    }
}