namespace CPInterview.Models
{
    public class EventResponse
    {
        public int Total { get; set; }
        public Event[] Items { get; set; } = Array.Empty<Event>();
    }
}