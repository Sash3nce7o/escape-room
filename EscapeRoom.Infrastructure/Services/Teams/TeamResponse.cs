namespace EscapeRoom.Infrastructure.Services.Teams
{
    public class TeamResponse
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string JoinCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int MemberCount { get; set; }

        public bool IsOwner { get; set; }
    }
}
