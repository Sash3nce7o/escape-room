namespace EscapeRoom.Tests.Helpers
{
    public sealed class FakeTimeProvider : TimeProvider
    {
        private DateTimeOffset utcNow;

        public FakeTimeProvider(DateTimeOffset start)
        {
            utcNow = start;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return utcNow;
        }

        public void Advance(TimeSpan duration)
        {
            utcNow = utcNow.Add(duration);
        }
    }
}
