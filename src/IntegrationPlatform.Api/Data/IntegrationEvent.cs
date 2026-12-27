namespace IntegrationPlatform.Api.Data
{
    public class IntegrationEvent
    {
        public Guid Id { get; set; }
        public string EventId { get; set; } = "";   // the ID the sender gives us
        public string Type { get; set; } = "";      // order.placed
        public string Payload { get; set; } = "";   // the JSON body
        public string Status { get; set; } = "Received";
        public DateTime ReceivedAtUtc { get; set; }
    }
}

