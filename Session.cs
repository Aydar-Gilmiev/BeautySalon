using BeautySalon.Models;

namespace BeautySalon;

internal static class Session
{
    public static Client? Client { get; set; }
    public static Employee? Employee { get; set; }
    public static Service? Service { get; set; }
    public static WorkSchedule? WorkSchedule { get; set; }
    public static Appointment? Appointment { get; set; }
}
