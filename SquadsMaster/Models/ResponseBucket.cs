namespace SquadsMaster.Models
{
    public enum LobbyStatus { Active, Expired, Deleted }

    public class ResponseBucket
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public List<ParticipantField> Fields { get; set; } = [];
        public List<Dictionary<string, string>> Responses { get; set; } = [];
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(7); // default 7 days
        public LobbyStatus Status { get; set; } = LobbyStatus.Active;
        public readonly object Lock = new();

        public bool IsExpired => Status == LobbyStatus.Expired
                              || (Status == LobbyStatus.Active && DateTime.UtcNow >= ExpiresAt);
    }
}