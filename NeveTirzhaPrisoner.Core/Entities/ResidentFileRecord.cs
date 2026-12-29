namespace NeveTirzahPrison
{
    public class ResidentFileRecord
    {
        public int PrisonerId { get; set; }
        public string ProfileJson { get; set; } = "{}";
        public DateTimeOffset UpdatedAtUtc { get; set; }
    }
}
