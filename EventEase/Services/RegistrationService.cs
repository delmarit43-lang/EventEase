using EventEase.Models;

namespace EventEase.Services;

public class RegistrationService
{
    private readonly List<RegistrationItem> registrations = [];

    public IReadOnlyList<RegistrationItem> GetRegistrations(int eventId) =>
        registrations.Where(item => item.EventId == eventId).ToList();

    public bool IsDuplicate(int eventId, string email) =>
        registrations.Any(item =>
            item.EventId == eventId &&
            item.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool Register(RegistrationItem registration)
    {
        if (IsDuplicate(registration.EventId, registration.Email))
        {
            return false;
        }

        registration.Email = registration.Email.Trim();
        registration.Name = registration.Name.Trim();
        registrations.Add(registration);
        return true;
    }

    public void SetAttended(int eventId, string email, bool attended)
    {
        var registration = registrations.FirstOrDefault(item =>
            item.EventId == eventId &&
            item.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (registration is not null)
        {
            registration.Attended = attended;
        }
    }
}
